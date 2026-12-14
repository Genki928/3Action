
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUpgradeManager : StageSelectBase
{
    [Serializable]
    class Upgrade
    {
        public int RequestGold => _requestGold;
        public int Value => _value;

        int _requestGold;
        int _value;

        public Upgrade(int requestGold, int value)
        {
            _requestGold = requestGold;
            _value = value;
        }
    }

    [Header("攻撃力")]
    [SerializeField] Text _requestGold;
    [SerializeField] Text _upgradePoint;
    [SerializeField] Text _power;

    [Header("体力")]
    [SerializeField] Text _healthRequestGold;
    [SerializeField] Text _healthUpgradePoint;
    [SerializeField] Text _health;

    [Header("文字色")]
    [SerializeField] Color _normalColor = Color.white;
    [SerializeField] Color _selectedColor = Color.yellow;

    [Header("文字サイズ")]
    [SerializeField] int _normalFontSize = 100;
    [SerializeField] int _selectedFontSize = 120;

    List<Upgrade> _upgrades = new()
    {
        new(0, 1),
        new(150, 2),
        new(300, 3),
        new(500, 4),
        new(700, 5)
    };

    List<Upgrade> _healthUpgrades = new()
    {
        new(0, 1),
        new(150, 2),
        new(300, 3),
        new(500, 4),
        new(700, 5)
    };

    // 0 = 攻撃力 / 1 = 体力
    int _arrowPos = 0;

    void Start()
    {
        ResetText();
        UpdateTextColor();
    }

    public override void Interact()
    {
        switch (_arrowPos)
        {
            case 0:
                UpgradePower();
                break;

            case 1:
                UpgradeHealth();
                break;
        }

        ResetText();
        UpdateTextColor();
    }

    public override void CursorUp()
    {
        _arrowPos--;

        if (_arrowPos < 0)
            _arrowPos = 1;

        UpdateTextColor();
    }

    public override void CursorDown()
    {
        _arrowPos++;

        if (_arrowPos > 1)
            _arrowPos = 0;

        UpdateTextColor();
    }

    // =====================================================
    // 攻撃力強化
    // =====================================================

    void UpgradePower()
    {
        if (GameData.upgradePoint >= _upgrades.Count - 1)
            return;

        int nextPoint = GameData.upgradePoint + 1;

        if (_upgrades[nextPoint].RequestGold > GameData.totalScore)
            return;

        GameData.totalScore -= _upgrades[nextPoint].RequestGold;
        GameData.upgradePoint = nextPoint;

        GameData.power = _upgrades[nextPoint].Value;
    }

    // =====================================================
    // 体力強化
    // =====================================================

    void UpgradeHealth()
    {
        if (GameData.upgradeHealthPoint >= _healthUpgrades.Count - 1)
            return;

        int nextPoint = GameData.upgradeHealthPoint + 1;

        if (_healthUpgrades[nextPoint].RequestGold > GameData.totalScore)
            return;

        GameData.totalScore -= _healthUpgrades[nextPoint].RequestGold;
        GameData.upgradeHealthPoint = nextPoint;

        // 初期最大体力3 + 強化段階
        GameData.maxHealth = 3 + GameData.upgradeHealthPoint;

        // 強化した分だけ現在体力も回復
        GameData.health = Mathf.Min(
            GameData.health + 1,
            GameData.maxHealth
        );
    }

    // =====================================================
    // テキスト更新
    // =====================================================

    void ResetText()
    {
        // 攻撃力
        _upgradePoint.text = GameData.upgradePoint == 0
            ? ""
            : "+" + GameData.upgradePoint;

        _requestGold.text = GameData.upgradePoint < _upgrades.Count - 1
            ? _upgrades[GameData.upgradePoint + 1].RequestGold.ToString()
            : "--- MAX ---";

        _power.text = "武器を鍛える";

        // 体力
        _healthUpgradePoint.text = GameData.upgradeHealthPoint == 0
            ? ""
            : "+" + GameData.upgradeHealthPoint;

        _healthRequestGold.text = GameData.upgradeHealthPoint < _healthUpgrades.Count - 1
            ? _healthUpgrades[GameData.upgradeHealthPoint + 1].RequestGold.ToString()
            : "--- MAX ---";

        _health.text = "訓練を受ける";

        NotifyStage();
    }

    // =====================================================
    // 選択中のテキスト変更
    // =====================================================

    void UpdateTextColor()
    {
        Text[] texts =
        {
            _power,
            _health
        };

        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i] == null) continue;

            bool selected = i == _arrowPos;

            texts[i].color = selected
                ? _selectedColor
                : _normalColor;

            texts[i].fontSize = selected
                ? _selectedFontSize
                : _normalFontSize;
        }
    }

    public override void Cancel()
    {
    }

    public override void CursorRight()
    {
    }

    public override void CursorLeft()
    {
    }
}
