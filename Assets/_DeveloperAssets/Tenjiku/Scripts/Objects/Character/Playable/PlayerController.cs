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
    [SerializeField] float INTERACT_RANGE = 2.0f; // 木を壊せる距離
    //[SerializeField] PlayerAttacker _attacker;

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
    //[SerializeField] AudioClip BushClip;

    public event Action OnUseItem;

    private bool moveSoundPlaying = false;

    // --- メソッド --- //
    protected override void Start()
    {
        base.Start();

        // ステータス設定
        _moveSpeed = new(MOVE_SPEED);
        _power = new(ATTACK_POWER);
        _health = new(START_HEALTH, 4);
        //_moveSpeed.AddEffect(new(100, 6.0f));
    }

    protected override void Update()
    {
        base.Update();

        if (_cooltime.Count > 0)
            _cooltime.RemoveAll(x => x.CooltimeUpdate(Time.deltaTime));
    }

    void LateUpdate()
    {
        _camera.position = new(transform.position.x, transform.position.y + DISTANCE_Y, transform.position.z + DISTANCE_Z);
    }

    void FixedUpdate()
    {
        if (_isKnockBack)
            return;

        //ベクトルの補正
        var vec = _isPaused ? 0.0f : _moveSpeed.Value;
        _rigidbody.linearVelocity = _moveVec * vec;
    }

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
        if (vec.x == 0.0f) return;

        // 右入力のとき反転(元のコードと同じ向き)
        _anim.SetFlip(vec.x > 0.0f);
    }
    public void Interact(InputAction.CallbackContext ctx)
    {
        // ボタンを押した瞬間の1回だけ処理する
        if (!ctx.performed || _isPaused || _isOpen) return;

        // 自分の周り(INTERACT_RANGE の球)にあるものを調べる
        var hits = Physics.OverlapSphere(transform.position, INTERACT_RANGE);
        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<InteractObj>(out var obj))
            {
                if (obj.Interact())
                    return;
            }
        }

        // アイテムを持っていない、または、アイテムがクールタイム中なら中断
        var handItem = _inventoryManager.MainhandItem;
        if (handItem == null || _cooltime.Exists(x => x.Item == handItem.Item.Id)) return;

        // 飛距離を持つポーションなら投擲
        if (handItem is PotionItem potion && potion.ThrowRange > 0.0f)
        {
            // 生成
            Vector3 pos = new(transform.position.x, transform.position.y + 1.0f, transform.position.z);
            var obj = Instantiate(_potion, pos, Quaternion.identity);

            // ベクトル、効果の受け渡し
            var range = potion.ThrowRange;
            Vector3 vec = new(_direction.x * range, 3.0f, _direction.z * range);
            obj.SetAbility(vec, handItem.Ability);

            // 終了
            _inventory.RemoveItem(_inventoryManager.MainhandIndexOfSlot, 1);
            Inventory.UpdateResultItems();
            return;
        }

        // 実行時効果を持たない、または、使用不可なら中断
        if (handItem?.Ability == null || !handItem.Item.CanUse) return;

        // メインハンドに持つアイテムが持つ、実行時におこる処理を実行
        bool check = false;
        InteractContext ictx = new(this);
        foreach (var ability in handItem.Ability)
        {
            // 実行時効果を持つなら関数を実行
            if (ability is InteractAbility impact)
            {
                impact.Interact(ictx);
                check = true;
            }
        }

        // 使い切りなら減少
        if (check)
        {
            _cooltime.Add(new(handItem.Item.Id, handItem.Item.Cooltime));
            if (handItem.Item.Once)
                _inventory.RemoveItem(_inventoryManager.MainhandIndexOfSlot, 1);
        }
        OnUseItem?.Invoke();
        Inventory.UpdateResultItems();
    }

    void OnTriggerStay(Collider col)
    {
        if (col.TryGetComponent<ItemObj>(out var item) && item.PickupCooltime == 0.0f)
        {
            Inventory.AddItem(item.Stack);
            Inventory.UpdateResultItems();
            Debug.Log("aaaaaaaaa" + Inventory.ResultItems[1]);
            Destroy(item.gameObject);
        }
    }

    void ItemOver(ItemStack stack)
    {
        ItemGenerator.Instance.ItemGenerate(transform.position, stack, 3.0f);
    }

    public void SetDisplayOpen(bool open) => _isOpen = open;

    protected override void OnEnable()
    {
        base.OnEnable();
        _inventory.OnOverItem += ItemOver;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _inventory.OnOverItem -= ItemOver;
    }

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

        /// <returns> 時間切れならtrue </returns>
        public bool CooltimeUpdate(float deltaTime)
        {
            _cooltime = Mathf.Max(0.0f, _cooltime - deltaTime);
            return _cooltime == 0.0f;
        }
    }

    private IEnumerator ResetMoveSound()
    {
        yield return new WaitForSeconds(MoveClip.length);
        moveSoundPlaying = false;
    }
}

