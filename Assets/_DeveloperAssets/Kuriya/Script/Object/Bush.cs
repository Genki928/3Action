
using UnityEngine;

public class Bush : InteractObj
{
    [Header("Material")]
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material collectedMaterial;
    [SerializeField] ItemStack _itemData;

    /// <summary>
    /// 茂みからアイテムを取得する
    /// </summary>
    public override bool Interact()
    {
        // すでに取得していたらreturnで返す
        if (_isCollected)
        {
            return false;
        }

        _isCollected = true;

        // マテリアルを変更
        meshRenderer.sharedMaterial = collectedMaterial;

        // ドロップ
        //inventory.AddItem(new(_itemData));
        ItemGenerator.Instance.ItemGenerate(transform.position, new(_itemData.Item, _itemData.Count));
        //SoundManager.Instance.PlaySE(BushClip);//ブッシュ壊したときの音

        return true;
    }

    /// <summary>
    /// アイテム取得状態をリセットする
    /// </summary>
    public void ResetBush()
    {
        _isCollected = false;
        meshRenderer.sharedMaterial = normalMaterial;
    }
}