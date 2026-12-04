using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorManager : MonoBehaviour
{
    // --- プロパティ ---
    public InventoryCursor InventoryCursor => _invCursor;

    // --- フィールド ---
    [SerializeField] InventoryCursor _invCursor;
    [SerializeField] CraftCursor _craCursor;
    CursorBase _currentCursor;
    bool _isOpen = false;
    bool _isInventory = true;

    // --- メソッド ---
    void Start()
    {
        _currentCursor = _invCursor;

        // 描画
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
    }

    public void CursorUp(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (_isInventory && _isOpen) _currentCursor.CursorUp();
        // 描画
        Draw();
    }

    public void CursorDown(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (_isInventory && _isOpen) _currentCursor.CursorDown();

        // 描画
        Draw();
    }

    public void CursorRight(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (_isInventory) _currentCursor.CursorRight();

        // 描画
        Draw();
    }

    public void CursorLeft(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        if (_isInventory) _currentCursor.CursorLeft();

        // 描画
        Draw();
    }

    void Draw()
    {
        ;
    }

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || !_isOpen) return;

        if (_isInventory) _invCursor.Interact();
    }

    public void SubInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || !_isOpen) return;

        if (_isInventory)
        {
            _invCursor.Throw();
        }
    }

    public void Mix(InputAction.CallbackContext ctx)
    {
        // 中断処理
        if (!ctx.performed ||
            !_isOpen || _isInventory) return;
        var vec = ctx.ReadValue<Vector2>();

        // 混ぜる関数を実行
        _craCursor.Mix(vec);
    }

    void OnEnable()
    {
        ;
    }

    void OnDisable()
    {
        ;
    }
}