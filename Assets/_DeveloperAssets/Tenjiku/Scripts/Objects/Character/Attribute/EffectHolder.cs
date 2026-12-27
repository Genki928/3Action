using System;
using System.Collections.Generic;

public class EffectHolder
{
    public List<IEffect> Effects { get; } = new();
    public void EffectUpdate(float deltaTime)
    {
        foreach (var effect in Effects)
            effect.Tick(deltaTime);
        Effects.RemoveAll(effect => effect.IsExpired);
    }
}

public interface IEffect
{
    public float Time { get; }
    public float Ratio { get; }
    public float Duration { get; }
    public bool IsExpired { get; }

    public void Tick(float deltaTime);
}

public class Effect<T> : IEffect
{
    public T Value { get; protected set; }
    public float Time { get; protected set; }
    public float Ratio => Time / Duration;
    public float Duration { get; }
    public bool IsExpired => Time == 0.0f;

    public Effect(T value, float time) =>
        (Value, Time, Duration) = (value, time, time);

    public void Tick(float deltaTime) =>
        Time = MathF.Max(0.0f, Time - deltaTime);
}