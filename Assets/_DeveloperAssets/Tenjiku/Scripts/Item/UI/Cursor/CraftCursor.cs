using System;
using UnityEngine;

public class CraftCursor : CursorBase
{
    [SerializeField] Cauldron _cauldron;
    CraftSlot _currentSlot;

    public event Action OnCraftItem;

    void Update()
    {
    }

    public override void CursorUp()
    {
        ;
    }

    public override void CursorDown()
    {
        ;
    }

    public override void CursorRight()
    {
        ;
    }

    public override void CursorLeft()
    {
        ;
    }

    public override void Interact()
    {
        ;
    }

    public override void SubInteract()
    {
        _cauldron.ReturnItem();
    }

    public override void UIClosed()
    {
        ;
    }

    public void Mix(Vector2 vec)
    {
        var (isMix, stack) = _cauldron.Mix(vec);
        if (!isMix) return;

        _ui.Inventory.AddItem(stack);
    }

    void CraftItem()
    {
        OnCraftItem?.Invoke();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        _cauldron.OnCraftItem += CraftItem;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _cauldron.OnCraftItem -= CraftItem;
    }
}