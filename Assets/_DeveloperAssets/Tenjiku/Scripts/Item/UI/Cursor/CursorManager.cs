using UnityEngine;
using UnityEngine.InputSystem;

public class CursorManager : MonoBehaviour
{
    // --- ÉvÉçÉpÉeÉB ---
    public InventoryCursor InventoryCursor => _invCursor;

    // --- ÉtÉBÅ[ÉãÉh ---
    [SerializeField] InventoryManager _ui;
    [SerializeField] InventoryCursor _invCursor;
    [SerializeField] CraftCursor _craCursor;
    CursorBase _currentCursor;


    // --- ÉÅÉ\ÉbÉh ---
    void Awake()
    {
        _invCursor.SetUI(_ui);
        //_craCursor.SetUI(_ui);
    }

    void Start()
    {
        _currentCursor = _invCursor;

        // ï`âÊ
        Draw();
    }

    public void CursorUp(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (_ui.IsInventory) _currentCursor.CursorUp();
        // ï`âÊ
        Draw();
    }

    public void CursorDown(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (_ui.IsInventory) _currentCursor.CursorDown();

        // ï`âÊ
        Draw();
    }

    public void CursorRight(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (_ui.IsInventory) _currentCursor.CursorRight();

        // ï`âÊ
        Draw();
    }

    public void CursorLeft(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (_ui.IsInventory) _currentCursor.CursorLeft();

        // ï`âÊ
        Draw();
    }

    void Draw()
    {
        ;
    }

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || !_ui.IsOpenUI) return;

        if (_ui.IsInventory) _invCursor.Interact();
    }

    public void SubInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || !_ui.IsOpenUI) return;

        if (_ui.IsInventory)
        {
            _invCursor.Throw();
        }
    }

    public void Mix(InputAction.CallbackContext ctx)
    {
        // íÜífèàóù
        if (!ctx.performed ||
            !_ui.IsOpenUI || _ui.IsInventory) return;
        var vec = ctx.ReadValue<Vector2>();

        // ç¨Ç∫ÇÈä÷êîÇé¿çs
        _craCursor.Mix(vec);
    }

    void UIOpend()
    {
        ;
    }

    void UIClosed()
    {
        // ï`âÊ
        Draw();
    }

    void OnEnable()
    {
        _ui.OnOpenUI += UIOpend;
        _ui.OnCloseUI += UIClosed;
    }

    void OnDisable()
    {
        _ui.OnOpenUI -= UIOpend;
        _ui.OnCloseUI -= UIClosed;
    }
}