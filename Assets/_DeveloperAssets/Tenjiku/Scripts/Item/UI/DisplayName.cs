using UnityEngine;
using UnityEngine.UI;

public class DisplayName : MonoBehaviour
{
    [SerializeField] PlayerController player;

    public void SetName(ItemStack stack)
    {
        var text = GetComponent<Text>();
        text.text = stack?.Item?.Name ?? "";
    }
}
