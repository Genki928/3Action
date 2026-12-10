using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class StageSelectInputManager : MonoBehaviour
{
    [Header("Бе Stage")]
    [SerializeField] StageSelectBase _startStage;
    [SerializeField] List<StageSelectBase> _stages = new();

    [Header("Бе MoveObject")]
    [SerializeField] GameObject _camera;
    [SerializeField] GameObject _background;

    [SerializeField] StageSelectBase _currentStage;
    int _currentStageIndex = 0;

    void Start()
    {
        if (!_stages.Contains(_startStage)) return;

        _currentStage = _startStage;
        _currentStageIndex = _stages.IndexOf(_startStage);
    }

    void Update()
    {
        ;
    }

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStage.Interact();
    }

    public void LCategoryChange(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStageIndex = Math.Max(0, --_currentStageIndex);
        _currentStage = _stages[_currentStageIndex];

        SetPos(-1);
    }

    public void RCategoryChange(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentStageIndex = Math.Min(++_currentStageIndex, _stages.Count - 1);
        _currentStage = _stages[_currentStageIndex];

        SetPos(1);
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

    void SetPos(int dir)
    {
        _background.transform.position =
            new(_currentStage.transform.position.x, _background.transform.position.y, _background.transform.position.z);
    }
}
