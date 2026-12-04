using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBase : CharacterBase
{
    [SerializeField] protected List<DropItem> _dropItem = new();
    [SerializeField] protected GameObject _deathEffect;

    // --- 共通フィールド ---
    protected CharacterBase _target;

    // 実際の移動方向
    protected Vector3 _currentDir;

    // スプライトが向く方向
    protected Vector3 _facingDirection;

    AnimControl _animControl;

    [Header("▼ Physics")]
    [SerializeField] protected float MOVE_SPEED = 1.0f;
    [SerializeField] protected float KNOCKBACK_POWER = 5.0f;
    [SerializeField] protected float KNOCKBACK_DURATION = 0.2f;

    [Header("▼ Status")]
    [SerializeField] protected int MAX_HP = 3;
    [SerializeField] protected int POWER = 1;

    [Header("▼ Facing")]
    [SerializeField] protected float FACING_DEADZONE = 0.1f;

    [Tooltip("反対方向への変更を確定するまでの時間")]
    [SerializeField] protected float FACING_CONFIRM_TIME = 0.2f;

    [Tooltip("一度向きを変えたあと、次の反転まで待つ時間")]
    [SerializeField] protected float FACING_HOLD_TIME = 0.3f;

    int _facingSign;
    int _pendingFacingSign;
    float _pendingFacingTimer;
    float _lastFlipTime;

    [Header("▼ Avoid")]
    [SerializeField] protected string OBSTACLE_TAG = "object";
    [SerializeField] protected float AVOID_DISTANCE = 3.0f;
    [SerializeField] protected float AVOID_RADIUS = 0.4f;
    [SerializeField] protected float TURN_SPEED = 10.0f;

    [Header("▼ Flee")]
    [SerializeField] protected float FLEE_SPEED_RATE = 1.0f;
    [SerializeField] protected float FLEE_FADE_DELAY = 5.0f;
    [SerializeField] protected float FLEE_FADE_DURATION = 2.0f;

    LegStateManager _phaseManager;
    float _fleeTimer;

    static readonly int BaseColorId =
        Shader.PropertyToID("_BaseColor");

    static readonly int ColorId =
        Shader.PropertyToID("_Color");


    // --- 初期化 ---
    protected override void Start()
    {
        base.Start();

        _animControl = GetComponentInChildren<AnimControl>();

        _health = new Health(MAX_HP, MAX_HP);
        _health.OnDamage += OnDamaged;

        _target = FindAnyObjectByType<PlayerController>();
        _phaseManager = FindAnyObjectByType<LegStateManager>();
    }


    // 昼は逃げる
    protected virtual bool IsFleeing =>
        _phaseManager != null &&
        _phaseManager.State is not RaidState;


    // --- 逃走時の透明化 ---
    void UpdateFleeFade(float dt)
    {
        if (!IsFleeing)
        {
            if (_fleeTimer > 0.0f)
            {
                _fleeTimer = 0.0f;
                SetAlpha(1.0f);
            }

            return;
        }

        _fleeTimer += dt;

        float fade =
            (_fleeTimer - FLEE_FADE_DELAY) /
            Mathf.Max(FLEE_FADE_DURATION, 0.01f);

        if (fade <= 0.0f)
            return;

        SetAlpha(1.0f - Mathf.Clamp01(fade));

        if (fade >= 1.0f)
            Destroy(gameObject);
    }


    // --- 透明度変更 ---
    void SetAlpha(float alpha)
    {
        if (_renderer == null)
            return;

        Material m = _renderer.material;

        int id = m.HasProperty(BaseColorId)
            ? BaseColorId
            : ColorId;

        if (!m.HasProperty(id))
            return;

        Color c = m.GetColor(id);
        c.a = alpha;

        m.SetColor(id, c);
    }


    // --- 移動処理 ---
    protected virtual void FixedUpdate()
    {
        UpdateFleeFade(Time.fixedDeltaTime);

        // ノックバック中は移動処理を行わない
        if (_isKnockBack)
            return;

        if (_target == null)
        {
            OnNoTarget();
            return;
        }

        // プレイヤーの方向
        Vector3 moveVec =
            _target.transform.position - transform.position;

        moveVec.y = 0.0f;

        // 昼はプレイヤーと反対方向へ
        bool fleeing = IsFleeing;

        if (fleeing)
            moveVec = -moveVec;

        if (moveVec.sqrMagnitude > 0.0f)
            moveVec.Normalize();

        // ★ 障害物回避前の方向を保存
        // スプライトはこの方向を向く
        _facingDirection = moveVec;

        // 障害物を避ける
        moveVec = AvoidObstacles(moveVec);

        // 移動方向をなめらかに変更
        if (_currentDir == Vector3.zero)
            _currentDir = moveVec;

        _currentDir = Vector3.Slerp(
            _currentDir,
            moveVec,
            TURN_SPEED * Time.fixedDeltaTime
        );

        // 移動速度
        float speed =
            MOVE_SPEED * (fleeing ? FLEE_SPEED_RATE : 1.0f);

        Vector3 vel = ComputeVelocity(_currentDir * speed);

        _rigidbody.linearVelocity = vel;

        // スプライトの向きを更新
        FaceMoveDirection(Time.fixedDeltaTime);
    }


    // --- ターゲットがいないとき ---
    protected virtual void OnNoTarget()
    {
        Vector3 v = _rigidbody.linearVelocity;

        _rigidbody.linearVelocity =
            new Vector3(0, v.y, 0);
    }


    // --- 最終的な速度 ---
    protected virtual Vector3 ComputeVelocity(Vector3 horizontalVel)
    {
        horizontalVel.y = _rigidbody.linearVelocity.y;

        return horizontalVel;
    }


    // --- 向きの決定 ---
    // デフォルトは移動意図の方向を向く
    // 敵ごとにオーバーライドして変更できる
    protected virtual float FacingX => _facingDirection.x;


    // --- スプライトの向き管理 ---
    protected void FaceMoveDirection(float dt)
    {
        float x = FacingX;

        // 横成分が小さい場合は現在の向きを維持
        if (Mathf.Abs(x) < FACING_DEADZONE)
        {
            _pendingFacingSign = 0;
            _pendingFacingTimer = 0f;
            return;
        }

        int desiredSign = x > 0f ? 1 : -1;

        // 初回だけは即座に向きを設定
        if (_facingSign == 0)
        {
            ApplyFacing(desiredSign);
            return;
        }

        // 現在と同じ向きなら反転待ちを解除
        if (desiredSign == _facingSign)
        {
            _pendingFacingSign = 0;
            _pendingFacingTimer = 0f;
            return;
        }

        // 反対方向への変更が始まった
        if (_pendingFacingSign != desiredSign)
        {
            _pendingFacingSign = desiredSign;
            _pendingFacingTimer = 0f;
        }

        // 反対方向が続いている時間を計測
        _pendingFacingTimer += dt;

        // 一定時間続かなければ反転しない
        if (_pendingFacingTimer < FACING_CONFIRM_TIME)
            return;

        // 前回の反転から一定時間経っているか確認
        if (Time.time - _lastFlipTime < FACING_HOLD_TIME)
            return;

        // 向きを変更
        ApplyFacing(desiredSign);
    }


    // --- 実際の反転処理 ---
    void ApplyFacing(int sign)
    {
        _facingSign = sign;
        _pendingFacingSign = 0;
        _pendingFacingTimer = 0f;
        _lastFlipTime = Time.time;

        // AnimControlがある場合
        if (_animControl != null)
        {
            _animControl.SetFlip(sign > 0);
            return;
        }

        // 通常のRendererの場合
        if (_renderer == null)
            return;

        _renderer.material.mainTextureScale =
            new Vector2(-sign, 1);

        _renderer.material.mainTextureOffset =
            new Vector2(sign > 0 ? 1 : 0, 0);
    }


    // --- ダメージ処理 ---
    void OnDamaged()
    {
        if (_health.Value <= 0)
        {
            OnDefeated();
        }
    }


    // --- 撃破処理 ---
    protected virtual void OnDefeated()
    {
        foreach (var item in _dropItem)
            item.Drop(this);

        if (_deathEffect != null)
        {
            Instantiate(
                _deathEffect,
                transform.position,
                _deathEffect.transform.rotation
            );
        }

        Destroy(gameObject);
    }


    protected virtual void OnDestroy()
    {
        if (_health != null)
            _health.OnDamage -= OnDamaged;
    }


    // --- 障害物回避 ---
    protected Vector3 AvoidObstacles(Vector3 moveVec)
    {
        if (moveVec == Vector3.zero)
            return moveVec;

        Vector3 origin =
            transform.position + Vector3.up * 0.5f;

        RaycastHit[] hits = Physics.SphereCastAll(
            origin,
            AVOID_RADIUS,
            moveVec,
            AVOID_DISTANCE
        );

        RaycastHit nearest = default;
        float nearestDist = float.MaxValue;
        bool found = false;

        foreach (var hit in hits)
        {
            if (!hit.collider.CompareTag(OBSTACLE_TAG))
                continue;

            if (hit.distance < nearestDist)
            {
                nearestDist = hit.distance;
                nearest = hit;
                found = true;
            }
        }

        if (!found)
            return moveVec;

        Vector3 side =
            Vector3.Cross(Vector3.up, moveVec);

        Vector3 toMe =
            transform.position - nearest.collider.bounds.center;

        toMe.y = 0.0f;

        if (Vector3.Dot(side, toMe) < 0.0f)
            side = -side;

        float t =
            1.0f - Mathf.Clamp01(nearestDist / AVOID_DISTANCE);

        t = Mathf.Clamp01(t * t * 2.0f);

        return Vector3.Lerp(moveVec, side, t).normalized;
    }


    // --- 衝突処理 ---
    protected virtual void OnCollisionEnter(Collision collision)
    {
        PlayerController player =
            collision.gameObject.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            player.Health.Damage(POWER);

            Vector3 knockBackDirection =
                player.transform.position - transform.position;

            player.KnockBack(
                knockBackDirection,
                KNOCKBACK_POWER,
                KNOCKBACK_DURATION
            );
        }
    }
}


// ==================================================
// ドロップアイテム
// ==================================================

[Serializable]
public class DropItem
{
    [SerializeField] int _dropChance = 0;
    [SerializeField] Item _stack;
    [SerializeField] int _count = 0;

    public void Drop(CharacterBase owner)
    {
        if (UnityEngine.Random.Range(1, 101) < _dropChance)
        {
            ItemGenerator.Instance.ItemGenerate(
                owner.transform.position,
                new(_stack, _count)
            );
        }
    }
}