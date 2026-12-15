using System;
using System.Collections.Generic;
using UnityEngine;

public class Cauldron : MonoBehaviour
{
    public bool IsMax => _items.Count >= 3;
    public bool IsLack => _items.Count < 2;
    List<Item> _items = new();
    [SerializeField] Item returnItem;
    [SerializeField] List<CraftSlot> _slot = new();
    [SerializeField] BranchMover _branch;

    [SerializeField] private Vector2 center = Vector2.zero; // 楕円の中心
    [SerializeField] private float radiusX = 3f;            // 横方向の半径
    [SerializeField] private float radiusY = 1.5f;          // 縦方向の半径
    [SerializeField] private float speed = 2f;              // 移動速度（rad/秒）

    [SerializeField] float TOTAL_MIX_ANGLE = 1080.0f;
    [SerializeField] float ANGLE_RESET_TIMER_LIMIT = 3.0f;
    [SerializeField] float ANGLE_REMOVE_VALUE = 45.0f;
    Vector2 _beforeDir = Vector2.zero;
    Vector2 _currentDir = Vector2.zero;
    float _totalMixAngle = 0.0f;
    float _AngleResetTimer = 0.0f;

    public event Action<List<Item>> OnReturnItem;

    void Start()
    {
        foreach (var slot in _slot)
            slot.SetImage(null, new(1.0f, 1.0f, 1.0f, 0.0f));
    }

    void Update()
    {
        if (_AngleResetTimer == ANGLE_RESET_TIMER_LIMIT)
        {
            _beforeDir = Vector2.zero;
            _totalMixAngle = Mathf.Max(0.0f, _totalMixAngle - ANGLE_REMOVE_VALUE);
        }
        else
            _AngleResetTimer = Mathf.Min(_AngleResetTimer + Time.deltaTime, ANGLE_RESET_TIMER_LIMIT);
    }

    void FixedUpdate()
    {
        for (int i = 0; i < _slot.Count; i++)
            _slot[i].Move(_totalMixAngle / TOTAL_MIX_ANGLE * speed, center, radiusX, radiusY, Mathf.PI * 2 / _slot.Count * i);

        if (_totalMixAngle == 0.0f) return;
        _branch.MoveUpdate();
    }

    public void ReceiveItem(Item item)
    {
        _items.Add(item);
        _slot[_items.Count - 1].SetImage(item.Sprite, new(1.0f, 1.0f, 1.0f, 1.0f));
    }

    public (bool isMix, ItemStack stack) Mix(Vector2 vec)
    {
        // スティックが原点なら中断
        if (vec.x == 0.0f && vec.y == 0.0f || vec == _beforeDir || !IsMax) return (false, null);

        // スティック回転後の角度が0.0fなら中断
        _beforeDir = _currentDir;
        _currentDir = vec;
        var angle = Vector2.SignedAngle(_beforeDir, _currentDir);
        if (angle == 0.0f) return (false, null);

        // 回転
        _totalMixAngle += Mathf.Abs(angle);
        Debug.Log(_totalMixAngle);
        _AngleResetTimer = 0.0f;

        if (_totalMixAngle < TOTAL_MIX_ANGLE) return (false, null);

        _totalMixAngle = 0.0f;
        return (true, Craft());
    }

    public PotionItem Craft()
    {
        foreach (var slot in _slot)
            slot.SetImage(null, new(1.0f, 1.0f, 1.0f, 1.0f));

        // 価値
        int value = 0;
        foreach (var item in _items)
            value += item.Value;
        int valueF = (int)(value * 1.2f);

        // 描画
        PotionGraphic graphic = new()
        {
            Priority = PotionPriority.None,
            Image = null
        };

        foreach (var potion in _items)
        {
            if (potion.Graphic.Priority > graphic.Priority)
            {
                graphic.Priority = potion.Graphic.Priority;
                graphic.Image = potion.Graphic.Image;
            }
        }

        //
        List<ItemAbility> abiList = new();
        foreach (var item in _items)
        {
            if (item.ItemAbility == null) continue;

            // 素材が持つ効能をポーションに入れていく
            foreach (var ability in item.ItemAbility)
                abiList.Add(ability);
        }

        // アイテム作成
        PotionItem craft = new(returnItem, 1);
        craft.AddComponent(new() { value = valueF, ability = abiList, graphic = graphic });

        _items = new();
        foreach (var slot in _slot)
            slot.SetImage(null, new(1.0f, 1.0f, 1.0f, 0.0f));

        return craft;
    }

    public void ReturnItem()
    {
        OnReturnItem?.Invoke(_items);
        _items = new();
        foreach (var slot in _slot)
            slot.SetImage(null, new(1.0f, 1.0f, 1.0f, 0.0f));
    }
}