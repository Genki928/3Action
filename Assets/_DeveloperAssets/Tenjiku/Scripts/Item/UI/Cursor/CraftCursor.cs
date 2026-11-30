using UnityEngine;

public class CraftCursor : CursorBase
{
    [SerializeField] Cauldron _cauldron;
    [SerializeField] float TOTAL_MIX_ANGLE = 1080.0f;
    [SerializeField] float ANGLE_RESET_TIMER_LIMIT = 3.0f;
    [SerializeField] float ANGLE_REMOVE_VALUE = 45.0f;
    Vector2 _beforeDir = Vector2.zero;
    Vector2 _currentDir = Vector2.zero;
    float _totalMixAngle = 0.0f;
    float _AngleResetTimer = 0.0f;

    void Update()
    {
        if (_AngleResetTimer == ANGLE_RESET_TIMER_LIMIT)
        {
            _beforeDir = Vector2.zero;
            _totalMixAngle = Mathf.Max(0.0f, _totalMixAngle - ANGLE_REMOVE_VALUE);
        }
        else
            _AngleResetTimer = Mathf.Min(_AngleResetTimer + Time.deltaTime, ANGLE_RESET_TIMER_LIMIT);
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

    protected override void UIClosed()
    {
        ;
    }

    public void Mix(Vector2 vec)
    {
        // スティックが原点なら中断
        if (vec.x == 0.0f && vec.y == 0.0f || vec == _beforeDir || !_cauldron.IsMax) return;

        // スティック回転後の角度が0.0fなら中断
        _beforeDir = _currentDir;
        _currentDir = vec;
        var angle = Vector2.SignedAngle(_beforeDir, _currentDir);
        if (angle == 0.0f) return;

        // 回転
        _totalMixAngle += Mathf.Abs(angle);
        Debug.Log(_totalMixAngle);
        _AngleResetTimer = 0.0f;

        if (_totalMixAngle < TOTAL_MIX_ANGLE) return;
        var item = _cauldron.Craft();
        _ui.Inventory.AddItem(item);
    }
}