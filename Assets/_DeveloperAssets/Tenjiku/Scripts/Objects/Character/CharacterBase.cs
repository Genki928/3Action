using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterBase : ObjectBase
{
    // --- プロパティ --- //
    public Health Health => _health;
    public MoveSpeed MoveSpeed => _moveSpeed;
    public Power Power => _power;

    // --- フィールド --- //
    protected Rigidbody _rigidbody;
    protected MoveSpeed _moveSpeed;
    protected Health _health = new(1);
    protected Power _power;
    protected EffectHolder _effectHolder = new();

    protected Renderer _renderer;

    /// <summary>
    /// ノックバック中かどうか
    /// </summary>
    protected bool _isKnockBack;

    [Header("▼ Damage Flash")]
    [SerializeField] protected float FLASH_DURATION = 0.25f;   // 光って戻るまでの時間
    [SerializeField] protected float FLASH_BRIGHTNESS = 3.0f;  // 色の明るさ倍率(大きいほど白に近づく)
    [SerializeField] protected float FLASH_EMISSION = 2.0f;    // 発光の強さ(マテリアルでEmissionが有効な場合)

    // 光らせるレンダラーの情報
    struct FlashTarget
    {
        public Renderer renderer;
        public bool hasBaseColor;
        public bool hasColor;
        public bool hasEmission;
        public Color originalColor;
    }

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");
    static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    FlashTarget[] _flashTargets;
    MaterialPropertyBlock _flashBlock;
    Coroutine _flashRoutine;

    // --- メソッド --- //
    protected virtual void Start()
    {
        _moveSpeed = new(_effectHolder, 1);
        _power = new(_effectHolder, 1);

        _rigidbody = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();

        CacheFlashTargets();
    }

    protected virtual void Update()
    {
        _effectHolder.EffectUpdate(Time.deltaTime);

    }

    /// <summary>
    /// キャラクターをノックバックさせる
    /// </summary>
    /// <param name="direction">ノックバックさせる方向</param>
    /// <param name="power">ノックバックの強さ</param>
    /// <param name="duration">ノックバックする時間</param>
    public virtual void KnockBack(Vector3 direction, float power, float duration)
    {
        direction.y = 0.0f;
        direction.Normalize();

        _isKnockBack = true;

        // 現在の速度をリセット
        _rigidbody.linearVelocity = Vector3.zero;

        // ノックバック
        _rigidbody.AddForce(direction * power, ForceMode.Impulse);

        // 一定時間後にノックバック解除
        Invoke(nameof(EndKnockBack), duration);
    }

    /// <summary>
    /// ノックバックを終了する
    /// </summary>
    void EndKnockBack()
    {
        _isKnockBack = false;
    }

    // =====================================================
    // ダメージ発光
    // =====================================================

    /// <summary>
    /// 光らせるレンダラーと、元の色を記録する
    /// </summary>
    void CacheFlashTargets()
    {
        _flashBlock = new MaterialPropertyBlock();

        var list = new List<FlashTarget>();

        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer))
                continue;

            Material mat = r.sharedMaterial;

            if (mat == null)
                continue;

            var target = new FlashTarget();
            target.renderer = r;
            target.hasBaseColor = mat.HasProperty(BaseColorId);
            target.hasColor = mat.HasProperty(ColorId);
            target.hasEmission = mat.HasProperty(EmissionColorId);

            if (target.hasBaseColor)
            {
                target.originalColor = mat.GetColor(BaseColorId);
            }
            else if (target.hasColor)
            {
                target.originalColor = mat.GetColor(ColorId);
            }
            else
            {
                target.originalColor = Color.white;
            }

            list.Add(target);
        }

        _flashTargets = list.ToArray();
    }

    /// <summary>
    /// ダメージを受けたときに、白く1回光らせる
    /// </summary>
    protected void StartFlash()
    {
        if (!isActiveAndEnabled)
            return;

        if (_flashRoutine != null)
        {
            StopCoroutine(_flashRoutine);
        }

        _flashRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        float elapsed = 0.0f;

        while (elapsed < FLASH_DURATION)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / FLASH_DURATION);

            // 0 → 1 → 0 を滑らかにたどる
            float intensity = Mathf.Sin(progress * Mathf.PI);

            ApplyFlash(intensity);

            yield return null;
        }

        // 元に戻す
        ApplyFlash(0.0f);

        _flashRoutine = null;
    }

    void ApplyFlash(float intensity)
    {
        if (_flashTargets == null)
            return;

        foreach (FlashTarget t in _flashTargets)
        {
            if (t.renderer == null)
                continue;

            // 白方向(明るさ倍率つき)へ寄せる
            Color flashColor = new Color(
                FLASH_BRIGHTNESS,
                FLASH_BRIGHTNESS,
                FLASH_BRIGHTNESS,
                t.originalColor.a
            );

            Color color = Color.Lerp(
                t.originalColor,
                flashColor,
                intensity
            );

            t.renderer.GetPropertyBlock(_flashBlock);

            if (t.hasBaseColor)
            {
                _flashBlock.SetColor(BaseColorId, color);
            }
            else if (t.hasColor)
            {
                _flashBlock.SetColor(ColorId, color);
            }

            if (t.hasEmission)
            {
                _flashBlock.SetColor(
                    EmissionColorId,
                    Color.white * (intensity * FLASH_EMISSION)
                );
            }

            t.renderer.SetPropertyBlock(_flashBlock);
        }
    }
}