using System.Collections.Generic;
using UnityEngine;

public class PotionItem : ItemStack
{
    public float ThrowRange
    {
        get
        {
            if (!_ability.Exists(x => x is AbilityAssetThrowRange)) return 0.0f;

            float total = 0.0f;
            foreach (var ability in _ability)
                if (ability is AbilityAssetThrowRange range)
                    total += range.ThrowRange;
            return total;
        }
    }

    public Material Material => _image.Material;

    PotionImage _image;

    public PotionItem(Item item, int count) : base(item, count)
    {
        _item = item;
        _count = count;
    }

    public void AddComponent(PotionComponent component)
    {
        _value = component.value;
        _image = component.graphic.Image;
        _ability = component.ability;

        if (_image == null) return;
        if (_ability != null && _ability.Exists(x => x is AbilityAssetThrowRange))
        {
            _sprite = _image.SprashSprite;
        }
        else
        {
            _sprite = _image.Sprite;
        }
    }
}

public struct PotionComponent
{
    public int value;
    public List<ItemAbility> ability;
    public PotionGraphic graphic;
}