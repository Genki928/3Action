using UnityEngine;
using UnityEngine.UI;

public class ItemTextDisplay : MonoBehaviour
{
    Text _text;
    [SerializeField] or _choice;
    [SerializeField] InventoryManager _inventoryManager;

    void Start()
    {
        _text = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetText(Item item)
    {
        if (_choice == or.Name) _text.text = item.Name;
        else _text.text = item.Lore;
    }

    enum or
    {
        Name,
        Lore
    }

    void OnEnable()
    {
        _inventoryManager.OnOpenUIItem += SetText;
    }

    void OnDisable()
    {
        _inventoryManager.OnOpenUIItem -= SetText;
    }
}
