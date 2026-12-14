
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    [Header("敵の設定")]
    public GameObject prefab;

    [Min(0f)]
    public float weight = 1f;

    [Min(0)]
    public int spawnStartDay = 0;
}

// 日ごとの出現設定
[System.Serializable]
public class DailySpawnSetting
{
    [Header("日数")]
    [Min(0)]
    public int day = 0;

    [Header("1日の出現上限")]
    [Min(0)]
    public int maxSpawnCount = 10;

    [Header("出現間隔")]
    [Min(0.1f)]
    public float interval = 3f;
}

public class EnemySpawner : MonoBehaviour
{
    [Header("▼ 出す敵")]
    [SerializeField] List<EnemySpawnEntry> _enemies = new();

    [Header("▼ 参照")]
    [SerializeField] Transform _player;
    [SerializeField] Camera _camera;
    [SerializeField] LegStateManager state;
    [SerializeField] StageBoundary _stageBoundary;

    [Header("▼ 出現ルール")]
    [SerializeField] int _maxEnemies = 10;
    [SerializeField] float _minSpawnDistance = 10f;
    [SerializeField] float _viewMargin = 0.1f;
    [SerializeField] float _stageMargin = 3f;

    [Header("▼ 日ごとの出現設定")]
    [SerializeField] List<DailySpawnSetting> _dailySettings = new();

    [Header("▼ 地面判定")]
    [SerializeField] LayerMask _groundMask = ~0;
    [SerializeField] float _rayStartHeight = 50f;
    [SerializeField] float _rayLength = 200f;
    [SerializeField] float _maxSlopeAngle = 30f;

    [Header("▼ 探索設定")]
    [SerializeField] int _candidateCount = 100;

    [Header("▼ 生成位置補正")]
    [SerializeField] float _spawnHeightOffset = 0.05f;

    readonly List<GameObject> _alive = new();

    // 出現管理
    float _spawnTimer;
    int _dailySpawnCount = 0;
    int _currentDay = -1;

    void Awake()
    {
        if (_camera == null)
            _camera = Camera.main;
    }

    void Update()
    {
        if (state == null || state.State is not RaidState)
            return;

        if (_player == null ||
            _stageBoundary == null ||
            _enemies.Count == 0)
            return;

        // 日数が変わったら出現数とタイマーをリセット
        if (_currentDay != state.Phase)
        {
            _currentDay = state.Phase;
            _dailySpawnCount = 0;
            _spawnTimer = 0f;

            Debug.Log($"スポーン設定更新: {_currentDay}日目");
        }

        // 生存している敵を更新
        _alive.RemoveAll(e => e == null);

        // 現在の日の設定を取得
        DailySpawnSetting setting = GetDailySetting();

        if (setting == null)
            return;

        // 1日の出現上限
        if (_dailySpawnCount >= setting.maxSpawnCount)
            return;

        // 同時出現数の上限
        if (_alive.Count >= _maxEnemies)
            return;

        // 出現間隔
        _spawnTimer += Time.deltaTime;

        if (_spawnTimer < setting.interval)
            return;

        if (TrySpawn())
        {
            _spawnTimer = 0f;
            _dailySpawnCount++;

            Debug.Log(
                $"本日の出現数: {_dailySpawnCount} / " +
                $"{setting.maxSpawnCount}"
            );
        }
    }

    // ---- 日ごとの設定取得 ----
    DailySpawnSetting GetDailySetting()
    {
        DailySpawnSetting result = null;

        foreach (var setting in _dailySettings)
        {
            if (setting == null)
                continue;

            if (state.Phase < setting.day)
                continue;

            if (result == null || setting.day > result.day)
                result = setting;
        }

        return result;
    }

    // ---- 敵の生成 ----
    bool TrySpawn()
    {
        GameObject prefab = PickPrefab();

        if (prefab == null)
        {
            Debug.LogWarning(
                "現在のフェイズで出現できる敵がありません"
            );

            return false;
        }

        if (!TryGetSpawnPoint(out Vector3 pos))
        {
            Debug.LogWarning(
                "出現位置が見つかりません。次回再試行します。"
            );

            return false;
        }

        // Prefabの見た目の底面を地面に合わせる
        pos = AdjustSpawnPosition(prefab, pos);

        GameObject enemy = Instantiate(
            prefab,
            pos,
            prefab.transform.rotation
        );

        _alive.Add(enemy);

        Debug.Log(
            $"敵出現成功: {enemy.name} / " +
            $"フェイズ: {state.Phase} / " +
            $"生存数: {_alive.Count} / " +
            $"位置: {pos}"
        );

        return true;
    }

    // ---- 敵の抽選 ----
    GameObject PickPrefab()
    {
        int currentPhase = state.Phase;

        float total = 0f;

        foreach (var e in _enemies)
        {
            if (e.prefab != null &&
                e.weight > 0f &&
                currentPhase >= e.spawnStartDay)
            {
                total += e.weight;
            }
        }

        if (total <= 0f)
            return null;

        float r = Random.value * total;

        foreach (var e in _enemies)
        {
            if (e.prefab == null ||
                e.weight <= 0f ||
                currentPhase < e.spawnStartDay)
                continue;

            r -= e.weight;

            if (r <= 0f)
                return e.prefab;
        }

        return null;
    }

    // ---- 出現位置の探索 ----
    bool TryGetSpawnPoint(out Vector3 pos)
    {
        pos = default;

        for (int i = 0; i < _candidateCount; i++)
        {
            // ステージ全体からランダムに取得
            Vector3 candidate =
                _stageBoundary.GetRandomPosition(_stageMargin);

            // プレイヤーとの距離
            Vector2 playerXZ = new Vector2(
                _player.position.x,
                _player.position.z
            );

            Vector2 candidateXZ = new Vector2(
                candidate.x,
                candidate.z
            );

            float distance = Vector2.Distance(
                playerXZ,
                candidateXZ
            );

            if (distance < _minSpawnDistance)
                continue;

            // カメラに映っていないか確認
            if (!IsOffScreen(candidate))
                continue;

            // 地面の位置を取得
            if (!TryGetGroundPosition(
                candidate,
                out Vector3 groundPos))
                continue;

            pos = groundPos;

            return true;
        }

        return false;
    }

    // ---- 地面の高さを取得 ----
    bool TryGetGroundPosition(
        Vector3 pos,
        out Vector3 groundPos
    )
    {
        Vector3 origin = new Vector3(
            pos.x,
            _player.position.y + _rayStartHeight,
            pos.z
        );

        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            Vector3.down,
            _rayLength,
            _groundMask,
            QueryTriggerInteraction.Ignore
        );

        float nearest = float.MaxValue;
        bool found = false;

        groundPos = default;

        foreach (var hit in hits)
        {
            // StageBoundary自身の壁は無視
            if (hit.collider.transform.IsChildOf(
                _stageBoundary.transform))
                continue;

            if (hit.distance >= nearest)
                continue;

            // 急な斜面を避ける
            if (Vector3.Angle(
                hit.normal,
                Vector3.up) > _maxSlopeAngle)
                continue;

            nearest = hit.distance;
            groundPos = hit.point;
            found = true;
        }

        return found;
    }

    // ---- 生成位置の補正 ----
    Vector3 AdjustSpawnPosition(
        GameObject prefab,
        Vector3 groundPos
    )
    {
        Renderer[] renderers =
            prefab.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return groundPos;

        // Renderer全体のBoundsを取得
        Bounds bounds = renderers[0].bounds;

        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        // Prefabの原点から見た見た目の底面までの距離
        float pivotToBottom =
            prefab.transform.position.y - bounds.min.y;

        // 地面の高さに合わせる
        groundPos.y += pivotToBottom + _spawnHeightOffset;

        return groundPos;
    }

    // ---- 画面外判定 ----
    bool IsOffScreen(Vector3 worldPos)
    {
        if (_camera == null)
            return true;

        Vector3 v = _camera.WorldToViewportPoint(worldPos);

        float m = _viewMargin;

        return v.z > 0f &&
               (
                   v.x < -m ||
                   v.x > 1f + m ||
                   v.y < -m ||
                   v.y > 1f + m
               );
    }
}
