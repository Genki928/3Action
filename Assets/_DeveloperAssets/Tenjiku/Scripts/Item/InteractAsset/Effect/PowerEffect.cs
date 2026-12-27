using UnityEngine;

[CreateAssetMenu(menuName = "Item/ItemAbility/InteractAsset/PowerEffect")]
public class InteractAssetPowerEffect : InteractAssetEffect
{
    public override string AbilityName => _name;
    string _name = "‰ö—Í";

    public override void Interact(InteractContext ctx)
    {
        ctx.character.Power.EffectHolder.Effects.Add(new PowerEffect(_value, _time));
    }
}