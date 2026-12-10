using System;
using UnityEngine;

public abstract class StageSelectBase : MonoBehaviour
{
    // イベント
    public event Action OnChangedScore;
    protected void NotifyStage() => OnChangedScore?.Invoke();

    // メソッド
    public virtual void Interact() { }
    public virtual void Cancel() { }
    public virtual void CursorUp() { }
    public virtual void CursorDown() { }
    public virtual void CursorRight() { }
    public virtual void CursorLeft() { }
}
