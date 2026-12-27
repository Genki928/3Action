public class Power : ModifierAttribute<int>
{
    // --- プロパティ --- //
    public override int Value
    {
        get
        {
            // 合計を取得
            int total = 0;
            foreach (var ef in _effectHolder.Effects)
            {
                if (ef is not PowerEffect power) continue;
                total += power.Value;
            }

            // 算出
            return _currentValue + total;
        }
    }

    // --- コンストラクタ --- //
    public Power(EffectHolder effectHolder, int start) =>
        (_effectHolder, _currentValue) = (effectHolder, start);
}

public class PowerEffect : Effect<int>
{
    public PowerEffect(int value, float time) : base(value, time) =>
        (Value, Time) = (value, time);
}