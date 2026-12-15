
using System.Collections;
using UnityEngine;

public class Bush : InteractObj
{
    [Header("Material")]
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material collectedMaterial;

    [Header("Item")]
    [SerializeField] ItemStack _itemData;

    [Header("Respawn")]
    [SerializeField] float RESPAWN_TIME = 120.0f;

    Coroutine _respawnCoroutine;

    /// <summary>
    /// 茂みからアイテムを取得する
    /// </summary>
    public override bool Interact()
    {
        // すでに取得していたらreturn
        if (_isCollected)
        {
            return false;
        }

        _isCollected = true;

        // マテリアルを変更
        meshRenderer.sharedMaterial = collectedMaterial;

        // アイテムをドロップ
        ItemGenerator.Instance.ItemGenerate(
            transform.position,
            new(_itemData.Item, _itemData.Count)
        );

        // 復活処理を開始
        if (_respawnCoroutine != null)
        {
            StopCoroutine(_respawnCoroutine);
        }

        _respawnCoroutine = StartCoroutine(RespawnBush());

        return true;
    }

    /// <summary>
    /// 一定時間後に茂みを復活させる
    /// </summary>
    IEnumerator RespawnBush()
    {
        yield return new WaitForSeconds(RESPAWN_TIME);

        ResetBush();

        _respawnCoroutine = null;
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
