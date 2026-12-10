
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class FlowerBeam : MonoBehaviour
{
    [Header("▼ Beam")]
    [SerializeField] float CHARGE_APPEAR_TIME = 0.25f;
    [SerializeField] float BEAM_HOLD_TIME = 2.0f;
    [SerializeField] float FADE_OUT_TIME = 0.75f;

    [SerializeField] float BEAM_DISTANCE = 20.0f;
    [SerializeField] float MAX_BEAM_WIDTH = 1.5f;
    [SerializeField] int DAMAGE = 2;

    [Header("▼ Outer Beam")]
    [SerializeField]
    Color ROOT_COLOR =
        new Color(0.95f, 0.65f, 1.0f, 1.0f);

    [SerializeField]
    Color TIP_COLOR =
        new Color(0.45f, 0.05f, 0.9f, 0.65f);

    [Header("▼ Muzzle Sphere")]
    [SerializeField] float MUZZLE_SPHERE_SIZE = 1.0f;

    [Header("▼ Glow Animation")]
    [SerializeField] float PULSE_SPEED = 5.0f;
    [SerializeField] float PULSE_WIDTH = 0.08f;
    [SerializeField] float PULSE_BRIGHTNESS = 0.2f;

    [Header("▼ Round Ends")]
    [SerializeField] int CORNER_VERTICES = 4;

    [Header("▼ Drawing")]
    [SerializeField] string SORTING_LAYER = "Default";
    [SerializeField] int SORTING_ORDER = 10;

    [Header("▼ Hit")]
    [SerializeField] LayerMask HIT_MASK = ~0;

    [Header("▼ Audio")]
    [SerializeField] AudioClip BeamSound;

    LineRenderer _line;

    GameObject _muzzleSphere;
    Renderer _muzzleRenderer;

    Material _runtimeMaterial;

    MaterialPropertyBlock _propertyBlock;

    Transform _owner;

    Vector3 _direction;
    Vector3 _startPosition;

    float _timer;
    float _totalLifeTime;

    bool _initialized;
    bool _canDamage;

    HashSet<PlayerController> _hitPlayers =
        new HashSet<PlayerController>();

    Gradient _outerGradient;


    // =====================================================
    // 初期化
    // =====================================================

    void Awake()
    {
        SoundManager.Instance.PlaySE(BeamSound);

        _line = GetComponent<LineRenderer>();

        SetupLineRenderer(_line);

        _runtimeMaterial = CreateBeamMaterial();

        if (_runtimeMaterial != null)
            _line.sharedMaterial = _runtimeMaterial;

        _propertyBlock = new MaterialPropertyBlock();

        CreateMuzzleSphere();

        _line.enabled = false;

        _outerGradient = new Gradient();
    }


    // =====================================================
    // マテリアル自動生成
    // =====================================================

    Material CreateBeamMaterial()
    {
        Shader shader = Shader.Find(
            "Universal Render Pipeline/Particles/Unlit"
        );

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            Debug.LogError("Beam Shaderが見つかりません");
            return null;
        }

        Material material = new Material(shader);

        material.name = "Runtime_FlowerBeam";

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", Color.white);

        if (material.HasProperty("_Color"))
            material.SetColor("_Color", Color.white);

        if (material.HasProperty("_Surface"))
            material.SetFloat("_Surface", 1.0f);

        if (material.HasProperty("_ZWrite"))
            material.SetFloat("_ZWrite", 0.0f);

        if (material.HasProperty("_ZTest"))
        {
            material.SetFloat(
                "_ZTest",
                (float)UnityEngine.Rendering.CompareFunction.LessEqual
            );
        }

        material.renderQueue = 3000;

        return material;
    }


    // =====================================================
    // LineRenderer設定
    // =====================================================

    void SetupLineRenderer(LineRenderer line)
    {
        if (line == null)
            return;

        line.positionCount = 2;
        line.useWorldSpace = true;

        // ビーム本体の両端は平ら
        line.numCapVertices = 0;

        line.numCornerVertices = CORNER_VERTICES;

        line.textureMode = LineTextureMode.Stretch;

        line.startWidth = 0.0f;
        line.endWidth = 0.0f;

        line.sortingLayerName = SORTING_LAYER;
        line.sortingOrder = SORTING_ORDER;

        line.startColor = Color.white;
        line.endColor = Color.white;
    }


    // =====================================================
    // 発射口の球体生成
    // =====================================================

    void CreateMuzzleSphere()
    {
        _muzzleSphere = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        _muzzleSphere.name = "Muzzle_Sphere";

        _muzzleSphere.transform.SetParent(
            transform,
            false
        );

        // 当たり判定は不要
        Collider col =
            _muzzleSphere.GetComponent<Collider>();

        if (col != null)
            Destroy(col);

        _muzzleRenderer =
            _muzzleSphere.GetComponent<Renderer>();

        if (_runtimeMaterial != null)
        {
            _muzzleRenderer.sharedMaterial =
                _runtimeMaterial;
        }

        _muzzleRenderer.sortingLayerName =
            SORTING_LAYER;

        _muzzleRenderer.sortingOrder =
            SORTING_ORDER + 1;

        _muzzleSphere.SetActive(false);
    }


    // =====================================================
    // ビーム生成
    // =====================================================

    public void Initialize(
        Vector3 startPosition,
        Vector3 direction,
        Transform owner)
    {
        _owner = owner;

        if (direction.sqrMagnitude < 0.001f)
        {
            Destroy(gameObject);
            return;
        }

        _direction = direction.normalized;
        _startPosition = startPosition;

        _timer = 0.0f;

        _totalLifeTime =
            CHARGE_APPEAR_TIME +
            BEAM_HOLD_TIME +
            FADE_OUT_TIME;

        _initialized = true;

        _canDamage = false;

        _line.enabled = true;

        if (_muzzleSphere != null)
            _muzzleSphere.SetActive(true);

        UpdateBeam();
    }


    // =====================================================
    // 更新
    // =====================================================

    void Update()
    {
        if (!_initialized)
            return;

        _timer += Time.deltaTime;

        if (_timer >= _totalLifeTime)
        {
            Destroy(gameObject);
            return;
        }

        UpdateBeam();
    }


    // =====================================================
    // ビーム描画
    // =====================================================

    void UpdateBeam()
    {
        float widthRate;
        float alpha = 1.0f;

        // 出現
        if (_timer < CHARGE_APPEAR_TIME)
        {
            float t = Mathf.Clamp01(
                _timer / CHARGE_APPEAR_TIME
            );

            widthRate = Mathf.SmoothStep(
                0.02f,
                1.0f,
                t
            );
        }
        // 維持
        else if (
            _timer <
            CHARGE_APPEAR_TIME + BEAM_HOLD_TIME
        )
        {
            widthRate = 1.0f;
        }
        // 消滅
        else
        {
            float fadeTimer =
                _timer -
                CHARGE_APPEAR_TIME -
                BEAM_HOLD_TIME;

            float t = Mathf.Clamp01(
                fadeTimer / FADE_OUT_TIME
            );

            widthRate = Mathf.Lerp(1.0f, 0.0f, t);
            alpha = 1.0f - t;
        }

        // 脈動
        float pulse = Mathf.Sin(
            Time.time * PULSE_SPEED
        );

        float pulseWidth =
            1.0f + pulse * PULSE_WIDTH;

        float width =
            MAX_BEAM_WIDTH *
            widthRate *
            pulseWidth;

        // ビーム本体
        _line.startWidth = width;
        _line.endWidth = width;

        UpdateGradient(alpha, pulse);

        // ビームの終端
        Vector3 endPosition =
            _startPosition + _direction * BEAM_DISTANCE;

        _line.SetPosition(0, _startPosition);
        _line.SetPosition(1, endPosition);

        // 発射口の球体
        UpdateMuzzleSphere(width, pulse, alpha);

        // 最大の太さに到達してから維持中だけダメージ
        _canDamage =
            _timer >= CHARGE_APPEAR_TIME &&
            _timer < CHARGE_APPEAR_TIME + BEAM_HOLD_TIME;

        if (_canDamage)
        {
            CheckPlayerHits(width);
        }
    }


    // =====================================================
    // 発射口の球体更新
    // =====================================================

    void UpdateMuzzleSphere(
        float width,
        float pulse,
        float alpha)
    {
        if (_muzzleSphere == null)
            return;

        // ビームの発射位置に配置
        _muzzleSphere.transform.position =
            _startPosition;

        // 球体の大きさをビームの太さに合わせる
        float sphereSize =
            width * MUZZLE_SPHERE_SIZE;

        _muzzleSphere.transform.localScale =
            Vector3.one * sphereSize;

        // 発光・色
        float brightness =
            1.0f + pulse * PULSE_BRIGHTNESS;

        Color sphereColor =
            ROOT_COLOR * brightness;

        sphereColor.a =
            ROOT_COLOR.a * alpha;

        _muzzleRenderer.GetPropertyBlock(
            _propertyBlock
        );

        _propertyBlock.SetColor(
            "_BaseColor",
            sphereColor
        );

        _propertyBlock.SetColor(
            "_Color",
            sphereColor
        );

        _muzzleRenderer.SetPropertyBlock(
            _propertyBlock
        );
    }


    // =====================================================
    // グラデーション
    // =====================================================

    void UpdateGradient(float alpha, float pulse)
    {
        float brightness =
            1.0f + pulse * PULSE_BRIGHTNESS;

        Color root = ROOT_COLOR * brightness;
        Color tip = TIP_COLOR * brightness;

        root.a = ROOT_COLOR.a * alpha;
        tip.a = TIP_COLOR.a * alpha;

        _outerGradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(root, 0.0f),
                new GradientColorKey(tip, 1.0f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(root.a, 0.0f),
                new GradientAlphaKey(tip.a, 1.0f)
            }
        );

        _line.colorGradient = _outerGradient;
    }


    // =====================================================
    // プレイヤーへのダメージ
    // =====================================================

    void CheckPlayerHits(float width)
    {
        float radius = Mathf.Max(
            width * 0.5f,
            0.05f
        );

        RaycastHit[] hits = Physics.SphereCastAll(
            _startPosition,
            radius,
            _direction,
            BEAM_DISTANCE,
            HIT_MASK,
            QueryTriggerInteraction.Collide
        );

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null)
                continue;

            // 発射元自身は無視
            if (
                _owner != null &&
                hit.collider.transform.root == _owner.root
            )
            {
                continue;
            }

            // プレイヤー以外は貫通
            PlayerController player =
                hit.collider.GetComponentInParent<PlayerController>();

            if (player == null)
                continue;

            // 同じプレイヤーには1回だけ
            if (_hitPlayers.Contains(player))
                continue;

            _hitPlayers.Add(player);

            if (player.Health != null)
            {
                player.Health.Damage(DAMAGE);
            }
        }
    }


    // =====================================================
    // 破棄
    // =====================================================

    void OnDestroy()
    {
        if (_runtimeMaterial != null)
            Destroy(_runtimeMaterial);
    }
}
