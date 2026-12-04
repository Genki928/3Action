using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(TrailRenderer))]
public class MagicProjectile : MonoBehaviour
{
    [Header("▼ Magic")]
    [SerializeField] float LIFE_TIME = 5.0f;

    [Header("▼ Trail")]
    [SerializeField] float TRAIL_TIME = 0.35f;
    [SerializeField] float START_WIDTH = 0.5f;
    [SerializeField] float MIN_VERTEX_DISTANCE = 0.01f;

    [Header("▼ Color")]
    [SerializeField]
    Color TAIL_COLOR = new Color(0.2f, 0.0f, 0.5f, 0.0f);

    [SerializeField]
    Color BODY_COLOR = new Color(0.55f, 0.1f, 1.0f, 0.9f);

    [SerializeField]
    Color HEAD_COLOR = new Color(0.85f, 0.55f, 1.0f, 1.0f);

    [Header("▼ Drawing")]
    [SerializeField] Material TRAIL_MATERIAL;
    [SerializeField] string SORTING_LAYER = "Default";
    [SerializeField] int SORTING_ORDER = 10;

    Rigidbody _rigidbody;
    SphereCollider _collider;
    TrailRenderer _trail;

    Material _runtimeMaterial;

    int _damage;
    Transform _owner;
    bool _initialized;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<SphereCollider>();
        _trail = GetComponent<TrailRenderer>();

        _rigidbody.useGravity = false;
        _rigidbody.isKinematic = false;
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        _rigidbody.collisionDetectionMode =
            CollisionDetectionMode.ContinuousSpeculative;

        _collider.isTrigger = true;
        _collider.radius = 0.25f;

        SetupTrail();
    }

    // ----------------------------------------
    // Trail設定
    // ----------------------------------------
    void SetupTrail()
    {
        _trail.time = TRAIL_TIME;
        _trail.minVertexDistance = MIN_VERTEX_DISTANCE;
        _trail.alignment = LineAlignment.View;

        _trail.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        _trail.receiveShadows = false;
        _trail.sortingLayerName = SORTING_LAYER;
        _trail.sortingOrder = SORTING_ORDER;

        // 帯状の幅
        _trail.widthMultiplier = START_WIDTH;

        _trail.widthCurve = new AnimationCurve(
            new Keyframe(0.0f, 0.05f),
            new Keyframe(0.15f, 0.8f),
            new Keyframe(0.5f, 1.0f),
            new Keyframe(0.85f, 1.0f),
            new Keyframe(1.0f, 0.65f)
        );

        // 色と透明度
        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(TAIL_COLOR, 0.0f),
                new GradientColorKey(BODY_COLOR, 0.65f),
                new GradientColorKey(HEAD_COLOR, 1.0f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1.0f, 0.0f),
                new GradientAlphaKey(0.7f, 0.65f),
                new GradientAlphaKey(0.0f, 1.0f)
            }
        );

        _trail.colorGradient = gradient;

        // マテリアル
        if (TRAIL_MATERIAL != null)
        {
            _trail.material = TRAIL_MATERIAL;
        }
        else
        {
            Shader shader = Shader.Find("Sprites/Default");

            _runtimeMaterial = new Material(shader);
            _trail.material = _runtimeMaterial;
        }

        _trail.emitting = false;
    }

    // ----------------------------------------
    // 魔法弾の初期化
    // ----------------------------------------
    public void Initialize(
        Vector3 direction,
        float speed,
        int damage,
        Transform owner)
    {
        _damage = damage;
        _owner = owner;

        direction.y = 0.0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            Destroy(gameObject);
            return;
        }

        direction.Normalize();

        _rigidbody.linearVelocity = Vector3.zero;

        _trail.Clear();

        _rigidbody.linearVelocity = direction * speed;

        _trail.emitting = true;
        _initialized = true;

        Destroy(gameObject, LIFE_TIME);
    }

    // ----------------------------------------
    // 命中判定
    // ----------------------------------------
    void OnTriggerEnter(Collider other)
    {
        if (!_initialized)
            return;

        // 自分自身には当たらない
        if (_owner != null &&
            other.transform.root == _owner.root)
        {
            return;
        }

        // プレイヤーに命中
        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            player.Health.Damage(_damage);

            Destroy(gameObject);
            return;
        }

        // その他のオブジェクトに接触した場合も消滅
        Destroy(gameObject);
    }

    // ----------------------------------------
    // 破棄処理
    // ----------------------------------------
    void OnDestroy()
    {
        if (_runtimeMaterial != null)
        {
            Destroy(_runtimeMaterial);
        }
    }
}