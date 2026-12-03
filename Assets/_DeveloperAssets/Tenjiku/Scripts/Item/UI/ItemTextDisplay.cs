using UnityEngine;
using UnityEngine.UI;

public class ItemTextDisplay : MonoBehaviour
{
    [SerializeField] or _choice;

    public void SetText(Item item)
    {
        var text = GetComponent<Text>();
        if (_choice == or.Name)
        {
            text.text = (item != null) ? item.Name : "";
        }
        else
        {
            text.text = (item != null) ? item.Lore : "";
        }
    }

    enum or
    {
        Name,
        Lore
    }
}
