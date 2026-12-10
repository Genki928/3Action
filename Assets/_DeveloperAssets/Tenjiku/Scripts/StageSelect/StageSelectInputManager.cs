using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class StageSelectInputManager : MonoBehaviour
{
    [SerializeField] StageSelectBase _startStage;
    [SerializeField] List<StageSelectBase> _stages = new();
    StageSelectBase _currentStage;
    int _currentStageIndex = 0;

    void Start()
    {
        if (!_stages.Contains(_startStage)) return;

        _currentStage = _startStage;
    }

    void Update()
    {
        ;
    }

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStageIndex = Math.Max(++_currentStageIndex, _stages.Count - 1);
        _currentStage = _stages[_currentStageIndex];
    }

    public void LCategoryChange(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStageIndex = Math.Max(0, --_currentStageIndex);
        _currentStage = _stages[_currentStageIndex];
    }

    public void RCategoryChange(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStage.Interact();
    }

    public void Cancel(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStage.Cancel();
    }

    public void CursorUp(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStage.CursorUp();
    }

    public void CursorDown(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStage.CursorDown();
    }

    public void CursorRight(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStage.CursorRight();
    }

    public void CursorLeft(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStage.CursorLeft();
    }
}
