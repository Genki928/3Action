
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : CharacterBase
{
    // --- プロパティ --- //
    public Inventory Inventory => _inventory;
    public int AttackPower => _power.Value;
    public Vector3 Direction => _direction;

    // --- フィールド --- //

    [Header("▼ Camera")]
    [SerializeField] Transform _camera;
    [SerializeField] float DISTANCE_Y, DISTANCE_Z;
    Vector3 _moveVec;

    [Header("▼ Physics")]
    [SerializeField] float MOVE_SPEED = 5.0f;
    [SerializeField] int START_HEALTH = 3;
    Vector3 _direction;

    [Header("▼ Interact")]
    [SerializeField] float INTERACT_RANGE = 2.0f;

    [Header("▼ Animation")]
    [SerializeField] AnimControl _anim;

    [Header("▼ Inventory")]
    [SerializeField] InventoryManager _inventoryManager;
    Inventory _inventory = new();
    List<ItemCooltime> _cooltime = new();
    bool _isOpen = false;

    [Header("▼ Attack")]
    [SerializeField] int ATTACK_POWER = 1;
    [SerializeField] PotionObj _potion;

    [Header("▼ Sound")]
    [SerializeField] AudioClip MoveClip;
    [SerializeField] AudioClip DamageClip;

    public event Action OnUseItem;

    private bool moveSoundPlaying = false;

    // --- 初期化 --- //

    protected override void Start()
    {
        base.Start();

        // 初期体力が設定されていない場合
        if (GameData.maxHealth <= 0)
            GameData.maxHealth = START_HEALTH;

        if (GameData.health <= 0)
            GameData.health = GameData.maxHealth;

        // 最大体力を超えないように調整
        GameData.health = Mathf.Min(
            GameData.health,
            GameData.maxHealth
        );

        // ステータス設定
        _moveSpeed = new(_effectHolder, MOVE_SPEED);
        _power = new(_effectHolder, GameData.power);
        _effectHolder.Effects.Add(new MoveSpeedEffect(100.0f, 3.0f));

        // 現在体力と最大体力を分けて設定
        _health = new(
            GameData.health,
            GameData.maxHealth
        );

        // 被弾イベント登録
        _health.OnDamage += OnDamaged;
    }

    protected override void Update()
    {
        base.Update();

        if (_cooltime.Count > 0)
            _cooltime.RemoveAll(x => x.CooltimeUpdate(Time.deltaTime));
    }

    void LateUpdate()
    {
        if (_camera == null)
            return;

        _camera.position = new(
            transform.position.x,
            transform.position.y + DISTANCE_Y,
            transform.position.z + DISTANCE_Z
        );
    }

    void FixedUpdate()
    {
        if (_isKnockBack)
            return;

        var vec = _isPaused ? 0.0f : _moveSpeed.Value;

        _rigidbody.linearVelocity = _moveVec * vec;
    }

    // =====================================================
    // 移動
    // =====================================================

    public void Move(InputAction.CallbackContext ctx)
    {
        var vec = ctx.ReadValue<Vector2>();

        _moveVec = new(vec.x, 0.0f, vec.y);

        if (!(vec.x == 0.0f && vec.y == 0.0f))
        {
            _direction = _moveVec;

            if (SoundManager.Instance != null && MoveClip != null)
            {
                if (!moveSoundPlaying)
                {
                    moveSoundPlaying = true;

                    SoundManager.Instance.PlaySE(MoveClip);

                    StartCoroutine(ResetMoveSound());
                }
            }
        }

        _anim.Play(vec == Vector2.zero ? "Idle" : "Walk");

        if (vec.x == 0.0f)
            return;

        _anim.SetFlip(vec.x > 0.0f);
    }

    // =====================================================
    // 被弾処理
    // =====================================================

    void OnDamaged()
    {
        if (SoundManager.Instance != null && DamageClip != null)
        {
            SoundManager.Instance.PlaySE(DamageClip);
        }

        StartFlash();
    }

    // =====================================================
    // インタラクト
    // =====================================================

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _isPaused || _isOpen)
            return;

        var hits = Physics.OverlapSphere(
            transform.position,
            INTERACT_RANGE
        );

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<InteractObj>(out var obj))
            {
                if (obj.Interact())
                    return;
            }
        }

        var handItem = _inventoryManager.MainhandItem;

        if (handItem == null ||
            _cooltime.Exists(x => x.Item == handItem.Item.Id))
            return;

        if (handItem is PotionItem potion && potion.ThrowRange > 0.0f)
        {
            Vector3 pos = new(
                transform.position.x,
                transform.position.y + 1.0f,
                transform.position.z
            );

            var obj = Instantiate(
                _potion,
                pos,
                Quaternion.identity
            );

            var range = potion.ThrowRange;

            Vector3 vec = new(
                _direction.x * range,
                3.0f,
                _direction.z * range
            );

            obj.SetAbility(vec, handItem.Ability, potion.Material);

            _inventory.RemoveItem(
                _inventoryManager.MainhandIndexOfSlot,
                1
            );

            Inventory.UpdateResultItems();

            return;
        }

        if (handItem?.Ability == null || !handItem.Item.CanUse)
            return;

        bool check = false;

        InteractContext ictx = new(this);

        foreach (var ability in handItem.Ability)
        {
            if (ability is InteractAbility impact)
            {
                impact.Interact(ictx);
                check = true;
            }
        }

        if (check)
        {
            _cooltime.Add(
                new(handItem.Item.Id, handItem.Item.Cooltime)
            );

            if (handItem.Item.Once)
            {
                _inventory.RemoveItem(
                    _inventoryManager.MainhandIndexOfSlot,
                    1
                );
            }
        }

        OnUseItem?.Invoke();

        Inventory.UpdateResultItems();
    }

    // =====================================================
    // アイテム取得
    // =====================================================

    void OnTriggerStay(Collider col)
    {
        if (col.TryGetComponent<ItemObj>(out var item) &&
            item.PickupCooltime == 0.0f)
        {
            Inventory.AddItem(item.Stack);

            Inventory.UpdateResultItems();

            Destroy(item.gameObject);
        }
    }

    void ItemOver(ItemStack stack)
    {
        ItemGenerator.Instance.ItemGenerate(
            transform.position,
            stack,
            3.0f
        );
    }

    public void SetDisplayOpen(bool open) => _isOpen = open;

    // =====================================================
    // 有効・無効
    // =====================================================

    protected override void OnEnable()
    {
        base.OnEnable();

        _inventory.OnOverItem += ItemOver;

        if (_health != null)
        {
            _health.OnDamage -= OnDamaged;
            _health.OnDamage += OnDamaged;
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        _inventory.OnOverItem -= ItemOver;

        if (_health != null)
        {
            _health.OnDamage -= OnDamaged;
        }
    }

    // =====================================================
    // クールタイム管理
    // =====================================================

    class ItemCooltime
    {
        public ItemId Item => _item;
        public float Cooltime => _cooltime;

        ItemId _item;
        float _cooltime = 0.0f;

        public ItemCooltime(ItemId item, float cooltime)
        {
            _item = item;
            _cooltime = cooltime;
        }

        public bool CooltimeUpdate(float deltaTime)
        {
            _cooltime = Mathf.Max(
                0.0f,
                _cooltime - deltaTime
            );

            return _cooltime == 0.0f;
        }
    }

    // =====================================================
    // 移動SEの再生管理
    // =====================================================

    private IEnumerator ResetMoveSound()
    {
        yield return new WaitForSeconds(0.25f);

        moveSoundPlaying = false;
    }
}
