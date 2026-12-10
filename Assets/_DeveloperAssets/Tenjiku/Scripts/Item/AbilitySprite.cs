using UnityEngine;

[CreateAssetMenu(menuName = "Item/PotionImage")]
public class PotionImage : ScriptableObject
{
    public Sprite Sprite => _sprite;
    public Sprite SprashSprite => _sprashSprite;
    public Material Material => _material;

    [SerializeField] Sprite _sprite;
    [SerializeField] Sprite _sprashSprite;
    [SerializeField] Material _material;
}

public enum PotionPriority
{
    Heal,
    Damage,
    Speed,
    Power,
}