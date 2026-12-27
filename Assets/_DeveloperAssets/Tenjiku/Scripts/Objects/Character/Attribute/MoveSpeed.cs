using UnityEngine;

public class MoveSpeed : ModifierAttribute<float>
{
    // --- プロパティ --- //
    public override float Value
    {
        get
        {
            // 合計を取得
            float total = 0;
            foreach (var ef in _effectHolder.Effects)
            {
                if (ef is not MoveSpeedEffect speed) continue;
                total += speed.Value;
            }

            // 算出
            return Mathf.Max(0.0f, _currentValue * ((100.0f + total) / 100.0f));
        }
    }

    // --- コンストラクタ --- //
    public MoveSpeed(EffectHolder effectHolder, float start) =>
        (_effectHolder, _currentValue) = (effectHolder, start);
}

public class MoveSpeedEffect : Effect<float>
{
    public MoveSpeedEffect(float value, float time) : base(value, time) =>
        (Value, Time) = (value, time);
}