using UnityEngine;
using static UnityEditor.Progress;

public class CraftCursor : CursorBase
{
    [SerializeField] Cauldron _cauldron;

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
}