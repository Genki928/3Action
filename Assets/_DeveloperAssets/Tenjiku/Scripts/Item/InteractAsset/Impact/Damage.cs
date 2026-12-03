using UnityEngine;

[CreateAssetMenu(menuName = "Item/ItemAbility/InteractAsset/Damage")]
public class InteractAssetDamage : InteractAssetImpact
{
    public override string AbilityName => _name;
    string _name = "ƒ_ƒ[ƒW";
    public override void Interact(InteractContext ctx)
    {
        ctx.character.Health.Damage(_value);
    }
}