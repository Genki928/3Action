using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponUpgradeManager : StageSelectBase
{
    [Serializable]
    class Upgrade
    {
        // プロパティ
        public int RequestGold => _requestGold;
        public int Power => _power;
        
        // フィールド
        int _requestGold = 0;
        int _power = 1;

        // コンストラクタ
        public Upgrade(int requestGold, int power)
        {
            _requestGold = requestGold;
            _power = power;
        }
    }

    [SerializeField] Text _requestGold;
    [SerializeField] Text _upgradePoint;
    [SerializeField] Text _power;
    List<Upgrade> _upgrades = new()
    {
        new(0, 1),
        new(150, 2),
        new(300, 3),
        new(500, 4),
        new(700, 5)
    };

    void Start()
    {
        ResetText();
    }

    void Update()
    {
        ;
    }

    public override void Interact()
    {
        if (_upgrades[GameData.upgradePoint + 1].RequestGold > GameData.totalScore ||
            GameData.upgradePoint == _upgrades.Count - 1) return;

        GameData.totalScore -= _upgrades[++GameData.upgradePoint].RequestGold;
        GameData.power = _upgrades[GameData.upgradePoint].Power;

        ResetText();
    }

    public override void Cancel()
    {
        ;
    }

    public override void CursorUp()
    {
        ;
    }

    public override void CursorDown()
    {
        ;
    }

    public override void CursorRight()
    {
        ;
    }

    public override void CursorLeft()
    {
        ;
    }

    void ResetText()
    {
        _upgradePoint.text = GameData.upgradePoint == 0 ? "" : "+" + GameData.upgradePoint.ToString();
        _requestGold.text = GameData.upgradePoint < _upgrades.Count - 1 ?
            _upgrades[GameData.upgradePoint + 1].RequestGold.ToString() : "--- MAX ---";
        _power.text = "攻撃力：" + _upgrades[GameData.upgradePoint].Power.ToString();
        NotifyStage();
    }
}