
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
    [SerializeField] int START_HEALTH = 4;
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

        // ステータス設定
        _moveSpeed = new(MOVE_SPEED);
        _power = new(GameData.power);
        _health = new(GameData.health, GameData.health);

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

        // ベクトルの補正
        var vec = _isPaused ? 0.0f : _moveSpeed.Value;

        _rigidbody.linearVelocity = _moveVec * vec;
    }

    // =====================================================
    // 移動
    // =====================================================

    public void Move(InputAction.CallbackContext ctx)
    {
        // 移動ベクトルの保存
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

        // 動いていれば歩行、止まっていればアイドル
        _anim.Play(vec == Vector2.zero ? "Idle" : "Walk");

        // 横入力がないときは、直前の向きを保つ
        if (vec.x == 0.0f)
            return;

        // 右入力のとき反転
        _anim.SetFlip(vec.x > 0.0f);
    }

    // =====================================================
    // 被弾処理
    // =====================================================

    void OnDamaged()
    {
        // ダメージSE
        if (SoundManager.Instance != null && DamageClip != null)
        {
            SoundManager.Instance.PlaySE(DamageClip);
        }

        // 被弾時の点滅
        StartFlash();
    }

    // =====================================================
    // インタラクト
    // =====================================================

    public void Interact(InputAction.CallbackContext ctx)
    {
        // ボタンを押した瞬間の1回だけ処理する
        if (!ctx.performed || _isPaused || _isOpen)
            return;

        // 自分の周りにあるものを調べる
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

        // アイテムを持っていない、またはクールタイム中なら中断
        var handItem = _inventoryManager.MainhandItem;

        if (handItem == null ||
            _cooltime.Exists(x => x.Item == handItem.Item.Id))
            return;

        // 飛距離を持つポーションなら投擲
        if (handItem is PotionItem potion && potion.ThrowRange > 0.0f)
        {
            // 生成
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

            // ベクトル、効果の受け渡し
            var range = potion.ThrowRange;

            Vector3 vec = new(
                _direction.x * range,
                3.0f,
                _direction.z * range
            );

            obj.SetAbility(vec, handItem.Ability);

            // 終了
            _inventory.RemoveItem(
                _inventoryManager.MainhandIndexOfSlot,
                1
            );

            Inventory.UpdateResultItems();

            return;
        }

        // 実行時効果を持たない、または使用不可なら中断
        if (handItem?.Ability == null || !handItem.Item.CanUse)
            return;

        // メインハンドに持つアイテムの実行時処理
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

        // 使い切りなら減少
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

        // 再有効化された場合もイベントを登録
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

        // イベント解除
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

        /// <returns>時間切れならtrue</returns>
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
