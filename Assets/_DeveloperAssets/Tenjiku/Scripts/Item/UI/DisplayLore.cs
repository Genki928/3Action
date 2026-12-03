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
            List<AbilityCount> list = new();
            foreach (var ability in stack.Ability)
            {
                var found = list.Find(x => x.ability == ability);
                if (found != null) found.count++;
                else list.Add(new(ability));
            }
            text.text = string.Join("\n", list.Select(x => $"ÅE{x.ability.AbilityName}"));
        }
    }

    class AbilityCount
    {
        public AbilityCount(ItemAbility ability)
        {
            this.ability = ability;
        }
        public ItemAbility ability;
        public int count = 0;
    }
}
