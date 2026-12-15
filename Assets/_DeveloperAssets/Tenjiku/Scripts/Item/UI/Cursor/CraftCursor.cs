using UnityEngine;

public class CraftCursor : CursorBase
{
    [SerializeField] Cauldron _cauldron;
    CraftSlot _currentSlot;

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

    protected override void OnEnable()
    {
        base.OnEnable();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }
}