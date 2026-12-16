using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : ObjectBase
{
    // --- プロパティ --- //
    public bool IsOpenUI => _isOpen;
    public ItemSlot[] ItemSlot => _itemSlot;
    public Inventory Inventory => _player.Inventory;
    public Cauldron Cauldron => _cauldron;
    public int MainhandIndexOfSlot => Array.FindIndex(_itemSlot, x => x == _cursor.InventoryCursor.Mainhand);
    public ItemStack MainhandItem => _cursor.InventoryCursor.Mainhand.Stack;

    // --- フィールド --- //
    [Header("▼ Inventory")]
    [SerializeField] PlayerController _player;
    [SerializeField] List<ItemStack> _startItem = new();
    [SerializeField] Cauldron _cauldron;

    [Header("▼ UI")]
    [SerializeField] CursorManager _cursor;
    [SerializeField] ItemSlot[] _itemSlot = new ItemSlot[15];
    [SerializeField] List<GameObject> _hotbarUI = new();
    [SerializeField] List<GameObject> _inventoryUI = new();
    [SerializeField] DisplayName _itemName;
    [SerializeField] DisplayLore _itemLore;
    bool _isOpen = false;
    bool _isInventory = true;

    // --- イベント --- //
    public event Action<bool> OnToggleCategory;

    // --- メソッド --- //
    void Start()
    {
        // 開始時のアイテムを付与
        foreach (var item in _startItem)
            _player.Inventory.AddItem(new(item.Item, item.Count));

        _itemName.SetName(_player.Inventory?.Stack[0] ?? null);
        _itemLore.SetLore(_player.Inventory?.Stack[0] ?? null);
    }

    /// <summary> インベントリのUIを開閉する </summary>
    public void ToggleCraftUI(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _isPaused) return;

        // 画面を切り替える
        _isOpen = !_isOpen;
        foreach (var hotbar in _hotbarUI)
            hotbar.SetActive(_isOpen);
        foreach (var inventory in _inventoryUI)
            inventory.SetActive(!_isOpen);

        // カーソルの位置が外れてたら修正
        if (_isOpen)
        {
            _itemName.SetName(_player.Inventory?.Stack[0] ?? null);
            _itemLore.SetLore(_player.Inventory?.Stack[0] ?? null);
        }
        else
        {
            _isInventory = true;
            _cauldron.ReturnItem();
        }
        _player.SetDisplayOpen(_isOpen);
        _cursor.SetOpen(_isOpen);
        _cursor.SetCategory(_isInventory);
    }

    public void CategoryChange(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || !_isOpen || _isPaused) return;

        _isInventory = !_isInventory;
        _cursor.SetCategory(_isInventory);
        OnToggleCategory?.Invoke(_isInventory);
    }

    /// <summary> インベントリの描画 </summary>
    public void Draw(Inventory inventory)
    {
        // インベントリのスロットの数を取得
        int hasItemCount = _player.Inventory.Stack.Length;
        for (int i = 0; i < _itemSlot.Length; i++)
        {
            // そのスロットがアイテムを持つなら、
            _itemSlot[i].GetItem(_player.Inventory.Stack[i]);

        }
    }

    void ChangedInventory()
    {
        var stack = _player.Inventory?.Stack[MainhandIndexOfSlot] ?? null;
        _itemName.SetName(stack);
        _itemLore.SetLore(stack);
    }

    void ReceiveItem(List<Item> items)
    {
        foreach (var item in items)
            _player.Inventory.AddItem(new(item, 1));
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        _player.Inventory.OnGetItem += Draw;
        _player.OnUseItem += ChangedInventory;
        _cauldron.OnReturnItem += ReceiveItem;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _player.Inventory.OnGetItem -= Draw;
        _player.OnUseItem -= ChangedInventory;
        _cauldron.OnReturnItem -= ReceiveItem;
    }
}

public enum InventoryCategory
{
    Inventory,
    Craft,
}