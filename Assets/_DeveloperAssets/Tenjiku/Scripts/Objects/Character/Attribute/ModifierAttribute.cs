using System.Collections.Generic;

public class ModifierAttribute<T> : Attribute<T>
{
    public EffectHolder EffectHolder => _effectHolder;
    protected List<Effect> _effects = new();
    protected EffectHolder _effectHolder;

    public void EffectUpdate(float deltaTime)
    {
        _effects.RemoveAll(ef => ef.RemoveTime(deltaTime));
    }
}