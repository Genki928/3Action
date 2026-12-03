using UnityEngine;
using UnityEngine.UI;

public class DisplayName : MonoBehaviour
{
    public void SetName(Item item)
    {
        var text = GetComponent<Text>();
        text.text = item?.Name;
    }
}
