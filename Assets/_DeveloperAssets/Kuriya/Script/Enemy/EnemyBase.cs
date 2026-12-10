using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBase : CharacterBase
{
    [SerializeField] protected List<DropItem> _dropItem = new();
    [SerializeField] protected GameObject _deathEffect;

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

    public int AttackPower => POWER;

    [Header("▼ Facing")]
    [SerializeField] protected float FACING_DEADZONE = 0.1f;
    [SerializeField] protected float FACING_CONFIRM_TIME = 0.2f;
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

    [Header("▼ Disappear Particles")]
    [SerializeField] int PARTICLE_COUNT = 120;
    [SerializeField]
    Color PARTICLE_COLOR =
        new Color(0.18f, 0.18f, 0.18f, 1.0f);
    [SerializeField] float PARTICLE_LIFE_MIN = 1.2f;
    [SerializeField] float PARTICLE_LIFE_MAX = 2.0f;
    [SerializeField] float PARTICLE_SPEED_MIN = 0.5f;
    [SerializeField] float PARTICLE_SPEED_MAX = 1.5f;
    [SerializeField] float PARTICLE_SIZE_MIN = 0.04f;
    [SerializeField] float PARTICLE_SIZE_MAX = 0.12f;

    [Header("▼ Audio")]
    [SerializeField] AudioClip Zombi_Audio;

    LegStateManager _phaseManager;
    float _fleeTimer;

    bool _isDisappearing;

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

    // --- 逃走時の消滅処理 ---
    void UpdateFleeFade(float dt)
    {
        if (_isDisappearing)
            return;

        if (!IsFleeing)
        {
            _fleeTimer = 0.0f;
            return;
        }

        _fleeTimer += dt;

        float disappearTime =
            FLEE_FADE_DELAY + FLEE_FADE_DURATION;

        if (_fleeTimer >= disappearTime)
        {
            DisappearWithParticles();
        }
    }

    // --- パーティクルによる消滅 ---
    void DisappearWithParticles()
    {
        if (_isDisappearing)
            return;

        _isDisappearing = true;

        // 移動を停止
        if (_rigidbody != null)
        {
            _rigidbody.linearVelocity = Vector3.zero;
        }

        // パーティクル生成
        CreateDisappearParticles();

        // 敵本体の描画を停止
        Renderer[] renderers =
            GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }

        // 当たり判定を停止
        Collider[] colliders =
            GetComponentsInChildren<Collider>();

        foreach (Collider c in colliders)
        {
            c.enabled = false;
        }

        // 敵本体を削除
        Destroy(gameObject);
    }

    // --- 消滅パーティクル生成 ---
    void CreateDisappearParticles()
    {
        GameObject effect = new GameObject("EnemyDisappearEffect");
        effect.transform.position = transform.position;

        ParticleSystem ps =
            effect.AddComponent<ParticleSystem>();

        ParticleSystemRenderer psRenderer =
            effect.GetComponent<ParticleSystemRenderer>();

        // Main
        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 2.5f;
        main.maxParticles = PARTICLE_COUNT;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(
            PARTICLE_LIFE_MIN,
            PARTICLE_LIFE_MAX
        );
        main.startSpeed = new ParticleSystem.MinMaxCurve(
            PARTICLE_SPEED_MIN,
            PARTICLE_SPEED_MAX
        );
        main.startSize = new ParticleSystem.MinMaxCurve(
            PARTICLE_SIZE_MIN,
            PARTICLE_SIZE_MAX
        );
        main.startColor = PARTICLE_COLOR;

        // Emission
        var emission = ps.emission;
        emission.enabled = false;

        // Shape
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.45f;

        // Velocity over Lifetime
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.5f, 0.5f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.5f, 1.5f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.5f, 0.5f);

        // Noise
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.5f;
        noise.frequency = 0.5f;
        noise.scrollSpeed = 0.5f;

        // Color over Lifetime
        var color = ps.colorOverLifetime;
        color.enabled = true;

        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(PARTICLE_COLOR, 0.0f),
                new GradientColorKey(PARTICLE_COLOR, 1.0f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );

        color.color = gradient;

        // Size over Lifetime
        var size = ps.sizeOverLifetime;
        size.enabled = true;

        AnimationCurve sizeCurve = new AnimationCurve(
            new Keyframe(0.0f, 1.0f),
            new Keyframe(1.0f, 0.0f)
        );

        size.size = new ParticleSystem.MinMaxCurve(1.0f, sizeCurve);

        // Material
        Shader shader = Shader.Find(
            "Universal Render Pipeline/Particles/Unlit"
        );

        if (shader == null)
        {
            shader = Shader.Find("Particles/Standard Unlit");
        }

        if (shader == null)
        {
            shader = Shader.Find("Sprites/Default");
        }

        if (shader != null)
        {
            Material particleMaterial = new Material(shader);

            // マテリアル側の色は白に固定
            if (particleMaterial.HasProperty("_BaseColor"))
            {
                particleMaterial.SetColor(
                    "_BaseColor",
                    Color.white
                );
            }

            if (particleMaterial.HasProperty("_Color"))
            {
                particleMaterial.SetColor(
                    "_Color",
                    Color.white
                );
            }

            psRenderer.sharedMaterial = particleMaterial;

            Destroy(particleMaterial, 3.0f);
        }

        // 描画設定
        psRenderer.renderMode = ParticleSystemRenderMode.Billboard;

        // 一度だけ放出
        ps.Emit(PARTICLE_COUNT);

        ps.Play();

        // パーティクル終了後に削除
        Destroy(effect, 3.0f);
    }

    // --- 移動処理 ---
    protected virtual void FixedUpdate()
    {
        if (_isDisappearing)
            return;

        if (_isPaused)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            return;
        }

        UpdateFleeFade(Time.fixedDeltaTime);

        if (_isDisappearing)
            return;

        if (_isKnockBack)
            return;

        if (_target == null)
        {
            OnNoTarget();
            return;
        }

        Vector3 moveVec =
            _target.transform.position - transform.position;

        moveVec.y = 0.0f;

        bool fleeing = IsFleeing;

        if (fleeing)
            moveVec = -moveVec;

        if (moveVec.sqrMagnitude > 0.0f)
            moveVec.Normalize();

        // 障害物回避前の方向を向きとして保存
        _facingDirection = moveVec;

        // 障害物回避
        moveVec = AvoidObstacles(moveVec);

        if (_currentDir == Vector3.zero)
            _currentDir = moveVec;

        _currentDir = Vector3.Slerp(
            _currentDir,
            moveVec,
            TURN_SPEED * Time.fixedDeltaTime
        );

        float speed =
            MOVE_SPEED * (fleeing ? FLEE_SPEED_RATE : 1.0f);

        Vector3 vel = ComputeVelocity(_currentDir * speed);

        _rigidbody.linearVelocity = vel;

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
    protected virtual float FacingX => _facingDirection.x;

    // --- スプライトの向き管理 ---
    protected void FaceMoveDirection(float dt)
    {
        float x = FacingX;

        if (Mathf.Abs(x) < FACING_DEADZONE)
        {
            _pendingFacingSign = 0;
            _pendingFacingTimer = 0f;
            return;
        }

        int desiredSign = x > 0f ? 1 : -1;

        if (_facingSign == 0)
        {
            ApplyFacing(desiredSign);
            return;
        }

        if (desiredSign == _facingSign)
        {
            _pendingFacingSign = 0;
            _pendingFacingTimer = 0f;
            return;
        }

        if (_pendingFacingSign != desiredSign)
        {
            _pendingFacingSign = desiredSign;
            _pendingFacingTimer = 0f;
        }

        _pendingFacingTimer += dt;

        if (_pendingFacingTimer < FACING_CONFIRM_TIME)
            return;

        if (Time.time - _lastFlipTime < FACING_HOLD_TIME)
            return;

        ApplyFacing(desiredSign);
    }

    // --- 実際の反転処理 ---
    void ApplyFacing(int sign)
    {
        _facingSign = sign;
        _pendingFacingSign = 0;
        _pendingFacingTimer = 0f;
        _lastFlipTime = Time.time;

        if (_animControl != null)
        {
            _animControl.SetFlip(sign > 0);
            return;
        }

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
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySE(Zombi_Audio);
            }

            OnDefeated();
            return;
        }

        // 生きていれば白く光る
        StartFlash();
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
            ItemGenerator.Instance.ItemDrop(
                owner.transform.position,
                new(_stack, _count),
                0.5f
            );
        }
    }
}