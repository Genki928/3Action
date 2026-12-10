using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class StageSelectInputManager : MonoBehaviour
{
    [Header("Бе Stage")]
    [SerializeField] StageSelectBase _startStage;
    [SerializeField] List<StageSelectBase> _stages = new();
    [SerializeField] Text _currentScore;
    StageSelectBase _currentStage;
    int _currentStageIndex = 0;

    [Header("Бе MoveObject")]
    [SerializeField] GameObject _canvas;

    void Start()
    {
        if (!_stages.Contains(_startStage)) return;

        ResetText();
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
        if (!ctx.performed || _currentStageIndex == 0) return;

        SetPos(Math.Max(0, --_currentStageIndex));
    }

    public void RCategoryChange(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed || _currentStageIndex == _stages.Count - 1) return;

        SetPos(Math.Min(++_currentStageIndex, _stages.Count - 1));
    }

    void SetPos(int nextIndex)
    {
        var spaceX = _currentStage.transform.position.x - _stages[nextIndex].transform.position.x;
        _currentStageIndex = nextIndex;
        _currentStage = _stages[_currentStageIndex];
        _canvas.transform.position = new(_canvas.transform.position.x + spaceX, _canvas.transform.position.y, _canvas.transform.position.z);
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

    void ResetText()
    {
        _currentScore.text = GameData.totalScore.ToString() + " Gold";
    }

    void OnEnable()
    {
        foreach (var stage in _stages)
            stage.OnChangedScore += ResetText;
    }

    void OnDisable()
    {
        foreach (var stage in _stages)
            stage.OnChangedScore -= ResetText;
    }
}
