using UnityEngine;
using UnityEngine.InputSystem;

public class CursorManager : ObjectBase
{
    // --- ÉvÉçÉpÉeÉB ---
    public InventoryCursor InventoryCursor => _invCursor;

    // --- ÉtÉBÅ[ÉãÉh ---
    [SerializeField] InventoryCursor _invCursor;
    [SerializeField] CraftCursor _craCursor;
    CursorBase _currentCursor;
    bool _isOpen = false;
    bool _isInventory = true;

    // --- ÉÅÉ\ÉbÉh ---
    void Start()
    {
        _currentCursor = _invCursor;

        // ï`âÊ
        Draw();
    }

    public void SetOpen(bool value)
    {
        _isOpen = value;
        if (!_isOpen)
        {
            _currentCursor.UIClosed();
        }
    }

    public void SetCategory(bool value)
    {
        _isInventory = value;
        if (_isInventory) _currentCursor = _invCursor;
        else _currentCursor = _craCursor;
    }

    public void CursorUp(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _isPaused || !_isOpen) return;

        _currentCursor.CursorUp();

        // ï`âÊ
        Draw();
    }

    public void CursorDown(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _isPaused || !_isOpen) return;

        _currentCursor.CursorDown();

        // ï`âÊ
        Draw();
    }

    public void CursorRight(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _isPaused || !_isOpen) return;

        _currentCursor.CursorRight();

        // ï`âÊ
        Draw();
    }

    public void CursorLeft(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _isPaused || !_isOpen) return;

        _currentCursor.CursorLeft();

        // ï`âÊ
        Draw();
    }

    void Draw()
    {
        ;
    }

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || !_isOpen || _isPaused) return;

        _currentCursor.Interact();
    }

    public void SubInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || !_isOpen || _isPaused) return;

        _currentCursor.SubInteract();
    }

    public void LMoveHotbar(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _isPaused || _isOpen) return;

        if (_currentCursor is InventoryCursor inv) inv.CursorLeft();

        // ï`âÊ
        Draw();
    }

    public void RMoveHotbar(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _isPaused || _isOpen) return;

        if (_currentCursor is InventoryCursor inv) inv.CursorRight();

        // ï`âÊ
        Draw();
    }

    public void Mix(InputAction.CallbackContext ctx)
    {
        // íÜífèàóù
        if (!ctx.performed ||
            !_isOpen || _isInventory || _isPaused) return;
        var vec = ctx.ReadValue<Vector2>();

        // ç¨Ç∫ÇÈä÷êîÇé¿çs
        _craCursor.Mix(vec);
    }
}