using UnityEngine;

public class Flower : EnemyBase
{
    [Header("▼ Beam")]
    [SerializeField] GameObject beamPrefab;
    [SerializeField] Transform beamPoint;

    [SerializeField] float BEAM_CHARGE_TIME = 1.0f;
    [SerializeField] float BEAM_COOLDOWN = 3.0f;

    [Header("▼ Prediction Line")]
    [SerializeField] LineRenderer predictionLine;
    [SerializeField] float PREDICTION_DISTANCE = 20.0f;
    [SerializeField] float PREDICTION_WIDTH = 0.15f;

    [SerializeField]
    Color PREDICTION_START_COLOR =
        new Color(0.8f, 0.4f, 1.0f, 0.8f);

    [SerializeField]
    Color PREDICTION_END_COLOR =
        new Color(0.4f, 0.0f, 1.0f, 0.15f);

    [Header("▼ Attack Range")]
    [SerializeField] float STOP_DISTANCE = 12.0f;
    [SerializeField] float REENGAGE_DISTANCE = 15.0f;
    [SerializeField] float MAX_HEIGHT_DIFFERENCE = 10.0f;

    [Header("▼ Charge Effect")]
    [SerializeField] Renderer flowerRenderer;

    [SerializeField]
    Color BEAM_COLOR =
        new Color(0.55f, 0.1f, 1.0f, 1.0f);

    [SerializeField] float BLINK_SPEED = 3.0f;
    [SerializeField] float BLINK_ACCELERATION = 5.0f;
    [SerializeField] float EMISSION_POWER = 2.0f;

    [Header("▼ SE")]
    [SerializeField] AudioClip chargeSE;

    // チャージ演出
    MaterialPropertyBlock _propertyBlock;
    Color _originalColor;

    int _baseColorId;
    int _colorId;
    int _emissionColorId;

    bool _hasBaseColor;
    bool _hasColor;
    bool _hasEmissionColor;

    // 攻撃状態
    enum FlowerState
    {
        Approach,
        Charge,
        Cooldown
    }

    FlowerState _state = FlowerState.Approach;
    float _stateTimer;

    // チャージ開始時に固定する照準位置
    Vector3 _lockedTargetPosition;


    // =====================================================
    // 初期化
    // =====================================================

    protected override void Start()
    {
        // EnemyBaseの初期化を必ず実行
        base.Start();

        _state = FlowerState.Approach;
        _stateTimer = 0.0f;

        SetupChargeEffect();
        SetupPredictionLine();
    }


    // =====================================================
    // ノックバック無効
    // =====================================================

    // Flowerはノックバックしない
    // (CharacterBase.KnockBack を virtual にしておく必要があります)
    public override void KnockBack(
        Vector3 direction,
        float power,
        float duration)
    {
    }


    // =====================================================
    // FixedUpdate
    // =====================================================

    protected override void FixedUpdate()
    {
        if (IsFleeing)
        {
            ResetChargeEffect();
            HidePredictionLine();

            _state = FlowerState.Approach;
            _stateTimer = 0.0f;

            base.FixedUpdate();
            return;
        }

        if (_isKnockBack)
            return;

        // ターゲットがいない場合は攻撃を中断
        // EnemyBase.OnNoTarget() 内のNullReferenceを回避
        if (_target == null)
        {
            ResetChargeEffect();
            HidePredictionLine();

            _state = FlowerState.Approach;
            _stateTimer = 0.0f;

            StopMovement();
            return;
        }

        Vector3 toTarget =
            _target.transform.position - transform.position;

        // 水平方向
        Vector3 horizontalDirection = toTarget;
        horizontalDirection.y = 0.0f;

        float horizontalDistance =
            horizontalDirection.magnitude;

        // 高さの差
        float heightDifference =
            Mathf.Abs(toTarget.y);

        // 攻撃開始条件
        bool canAttack =
            horizontalDistance <= STOP_DISTANCE &&
            heightDifference <= MAX_HEIGHT_DIFFERENCE;

        switch (_state)
        {
            case FlowerState.Approach:

                UpdateApproach(
                    horizontalDistance,
                    horizontalDirection,
                    canAttack
                );

                break;

            case FlowerState.Charge:

                UpdateCharge(horizontalDistance);

                break;

            case FlowerState.Cooldown:

                UpdateCooldown(
                    horizontalDistance,
                    horizontalDirection
                );

                break;
        }
    }


    // =====================================================
    // 接近
    // =====================================================

    void UpdateApproach(
        float distance,
        Vector3 direction,
        bool canAttack)
    {
        if (canAttack)
        {
            StopMovement();

            StartCharge();
            return;
        }

        MoveTowardsTarget(direction);
    }


    // =====================================================
    // チャージ開始
    // =====================================================

    void StartCharge()
    {
        // この瞬間のプレイヤー位置を固定
        _lockedTargetPosition =
            _target.transform.position;

        _state = FlowerState.Charge;
        _stateTimer = 0.0f;

        StopMovement();

        // チャージ開始SE
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySE(chargeSE);
        }

        // 固定した位置を向く
        LookAtTarget(
            _lockedTargetPosition - transform.position
        );

        ShowPredictionLine();
        UpdatePredictionLine();
    }


    // =====================================================
    // チャージ中
    // =====================================================

    void UpdateCharge(float distance)
    {
        StopMovement();

        // チャージ中も固定した位置を向く
        // 現在のプレイヤー位置は追わない
        LookAtTarget(
            _lockedTargetPosition - transform.position
        );

        // 一定以上離れたら攻撃をキャンセル
        if (distance > REENGAGE_DISTANCE)
        {
            ResetChargeEffect();
            HidePredictionLine();

            _state = FlowerState.Approach;
            _stateTimer = 0.0f;

            return;
        }

        _stateTimer += Time.fixedDeltaTime;

        UpdateChargeEffect();
        UpdatePredictionLine();

        if (_stateTimer >= BEAM_CHARGE_TIME)
        {
            ResetChargeEffect();
            HidePredictionLine();

            FireBeam();

            _state = FlowerState.Cooldown;
            _stateTimer = 0.0f;
        }
    }


    // =====================================================
    // 予測線
    // =====================================================

    void SetupPredictionLine()
    {
        if (predictionLine == null)
            return;

        predictionLine.positionCount = 2;
        predictionLine.useWorldSpace = true;

        predictionLine.startWidth = PREDICTION_WIDTH;
        predictionLine.endWidth = PREDICTION_WIDTH;

        predictionLine.enabled = false;

        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(
                    PREDICTION_START_COLOR,
                    0.0f
                ),

                new GradientColorKey(
                    PREDICTION_END_COLOR,
                    1.0f
                )
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(
                    PREDICTION_START_COLOR.a,
                    0.0f
                ),

                new GradientAlphaKey(
                    PREDICTION_END_COLOR.a,
                    1.0f
                )
            }
        );

        predictionLine.colorGradient = gradient;
    }


    void ShowPredictionLine()
    {
        if (predictionLine == null)
            return;

        predictionLine.enabled = true;
    }


    void UpdatePredictionLine()
    {
        if (predictionLine == null)
            return;

        if (!predictionLine.enabled)
            return;

        Vector3 startPosition = beamPoint != null
            ? beamPoint.position
            : transform.position;

        Vector3 direction =
            (_lockedTargetPosition - startPosition).normalized;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Vector3 endPosition =
            startPosition + direction * PREDICTION_DISTANCE;

        predictionLine.SetPosition(0, startPosition);
        predictionLine.SetPosition(1, endPosition);
    }


    void HidePredictionLine()
    {
        if (predictionLine != null)
            predictionLine.enabled = false;
    }


    // =====================================================
    // ビーム発射
    // =====================================================

    void FireBeam()
    {
        if (beamPrefab == null)
        {
            Debug.LogWarning(
                "Flower: Beam Prefab が設定されていません。",
                this
            );

            return;
        }

        Vector3 startPosition = beamPoint != null
            ? beamPoint.position
            : transform.position;

        // チャージ開始時に固定した位置を狙う
        Vector3 fireDirection =
            (_lockedTargetPosition - startPosition).normalized;

        if (fireDirection.sqrMagnitude < 0.001f)
            return;

        GameObject beam = Instantiate(
            beamPrefab,
            startPosition,
            Quaternion.identity
        );

        FlowerBeam beamScript =
            beam.GetComponent<FlowerBeam>();

        if (beamScript != null)
        {
            beamScript.Initialize(
                startPosition,
                fireDirection,
                transform
            );
        }
        else
        {
            Debug.LogWarning(
                "Flower: FlowerBeam が見つかりません。",
                beam
            );

            Destroy(beam);
        }
    }


    // =====================================================
    // クールダウン
    // =====================================================


    void UpdateCooldown(
        float distance,
        Vector3 direction)
    {
        // クールダウン中は移動しない
        StopMovement();

        // 向きだけプレイヤーに合わせる
        LookAtTarget(direction);

        _stateTimer += Time.fixedDeltaTime;

        if (_stateTimer >= BEAM_COOLDOWN)
        {
            _stateTimer = 0.0f;

            Vector3 toTarget =
                _target.transform.position - transform.position;

            Vector3 horizontalDirection = toTarget;
            horizontalDirection.y = 0.0f;

            float horizontalDistance =
                horizontalDirection.magnitude;

            float heightDifference =
                Mathf.Abs(toTarget.y);

            bool canAttack =
                horizontalDistance <= STOP_DISTANCE &&
                heightDifference <= MAX_HEIGHT_DIFFERENCE;

            if (canAttack)
            {
                StartCharge();
            }
            else
            {
                _state = FlowerState.Approach;
            }
        }
    }



    // =====================================================
    // 移動
    // =====================================================

    void MoveTowardsTarget(Vector3 direction)
    {
        direction.y = 0.0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            StopMovement();
            return;
        }

        direction.Normalize();

        _facingDirection = direction;

        Vector3 moveDirection =
            AvoidObstacles(direction);

        if (_currentDir == Vector3.zero)
        {
            _currentDir = moveDirection;
        }

        _currentDir = Vector3.Slerp(
            _currentDir,
            moveDirection,
            TURN_SPEED * Time.fixedDeltaTime
        );

        // 元の移動速度計算を維持
        Vector3 velocity = ComputeVelocity(
            _currentDir * MOVE_SPEED
        );

        _rigidbody.linearVelocity = velocity;

        // 元の向き制御を維持
        FaceMoveDirection(Time.fixedDeltaTime);
    }


    // =====================================================
    // 移動停止
    // =====================================================

    void StopMovement()
    {
        _currentDir = Vector3.zero;

        if (_rigidbody == null)
            return;

        Vector3 velocity = _rigidbody.linearVelocity;

        _rigidbody.linearVelocity = new Vector3(
            0.0f,
            velocity.y,
            0.0f
        );
    }


    // =====================================================
    // プレイヤーを見る
    // =====================================================

    void LookAtTarget(Vector3 direction)
    {
        direction.y = 0.0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        _facingDirection = direction.normalized;

        // 元の向き制御を維持
        FaceMoveDirection(Time.fixedDeltaTime);
    }


    // =====================================================
    // チャージ演出の初期設定
    // =====================================================

    void SetupChargeEffect()
    {
        if (flowerRenderer == null)
        {
            flowerRenderer = _renderer;
        }

        if (flowerRenderer == null)
            return;

        _propertyBlock = new MaterialPropertyBlock();

        Material mat = flowerRenderer.sharedMaterial;

        if (mat == null)
            return;

        _baseColorId =
            Shader.PropertyToID("_BaseColor");

        _colorId =
            Shader.PropertyToID("_Color");

        _emissionColorId =
            Shader.PropertyToID("_EmissionColor");

        _hasBaseColor = mat.HasProperty(_baseColorId);
        _hasColor = mat.HasProperty(_colorId);
        _hasEmissionColor = mat.HasProperty(_emissionColorId);

        if (_hasBaseColor)
        {
            _originalColor = mat.GetColor(_baseColorId);
        }
        else if (_hasColor)
        {
            _originalColor = mat.GetColor(_colorId);
        }
        else
        {
            _originalColor = Color.white;
        }
    }


    // =====================================================
    // チャージ中の点滅
    // =====================================================

    void UpdateChargeEffect()
    {
        if (flowerRenderer == null || _propertyBlock == null)
            return;

        float progress = Mathf.Clamp01(
            _stateTimer / BEAM_CHARGE_TIME
        );

        float speed =
            BLINK_SPEED + BLINK_ACCELERATION * progress;

        float blink =
            (Mathf.Sin(
                Time.time * speed * Mathf.PI * 2.0f
            ) + 1.0f) * 0.5f;

        float intensity =
            Mathf.Lerp(0.3f, 1.0f, progress) * blink;

        Color color = Color.Lerp(
            _originalColor,
            BEAM_COLOR,
            intensity
        );

        Color emission =
            BEAM_COLOR * intensity * EMISSION_POWER;

        flowerRenderer.GetPropertyBlock(_propertyBlock);

        if (_hasBaseColor)
        {
            _propertyBlock.SetColor(
                _baseColorId,
                color
            );
        }
        else if (_hasColor)
        {
            _propertyBlock.SetColor(
                _colorId,
                color
            );
        }

        if (_hasEmissionColor)
        {
            _propertyBlock.SetColor(
                _emissionColorId,
                emission
            );
        }

        flowerRenderer.SetPropertyBlock(_propertyBlock);
    }


    // =====================================================
    // チャージ演出を元に戻す
    // =====================================================

    void ResetChargeEffect()
    {
        if (flowerRenderer == null || _propertyBlock == null)
            return;

        flowerRenderer.GetPropertyBlock(_propertyBlock);

        if (_hasBaseColor)
        {
            _propertyBlock.SetColor(
                _baseColorId,
                _originalColor
            );
        }
        else if (_hasColor)
        {
            _propertyBlock.SetColor(
                _colorId,
                _originalColor
            );
        }

        if (_hasEmissionColor)
        {
            _propertyBlock.SetColor(
                _emissionColorId,
                Color.black
            );
        }

        flowerRenderer.SetPropertyBlock(_propertyBlock);
    }


    // =====================================================
    // 破棄
    // =====================================================

    protected override void OnDestroy()
    {
        ResetChargeEffect();
        HidePredictionLine();

        base.OnDestroy();
    }
}