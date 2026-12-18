using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DisplayLore : MonoBehaviour
{
    public void SetLore(ItemStack stack)
    {
        var text = GetComponent<Text>();
        if (stack is not PotionItem)
        {
            text.text = stack?.Item?.Lore;
            return;
        }
        else
        {
            text.text = string.Join("\n", stack.Ability.Select(ability => $"ÅE{ability.AbilityName}"));
        }
    }
}