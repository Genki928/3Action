using System;
using UnityEngine;
using UnityEngine.UI;

public class PaymentManager : StageSelectBase
{
    [SerializeField] Text _debtText;
    [SerializeField] Text _repaymentText;
    int _repaymentAmount = 0;

    [SerializeField] int UaD_AMOUNT = 100;
    [SerializeField] int MORE_UaD_AMOUNT = 1000;

    void Start()
    {
        _debtText.text = GameData.debtScore.ToString() + " Gold";
        _repaymentText.text = _repaymentAmount.ToString() + " Gold";
    }

    void Update()
    {
        ;
    }

    public override void Interact()
    {
        // 借金の返済
        GameData.debtScore -= _repaymentAmount;
        GameData.totalScore -= _repaymentAmount;
        _repaymentAmount = 0;

        // テキストの描画
        NotifyStage();
        _debtText.text = GameData.debtScore.ToString() + " Gold";
        _repaymentText.text = _repaymentAmount.ToString() + " Gold";

        // シーン遷移
        if (GameData.debtScore > 0) return;
        SceneFader.Load("result");
    }

    public override void Cancel()
    {
        ;
    }

    public override void CursorUp()
    {
        var amount = _repaymentAmount + UaD_AMOUNT;
        if (amount > GameData.totalScore) return;

        _repaymentAmount = Math.Min(GameData.debtScore, amount);
        SetText();
    }

    public override void CursorDown()
    {
        var amount = _repaymentAmount - UaD_AMOUNT;

        _repaymentAmount = Math.Max(0, amount);
        SetText();
    }

    public override void CursorRight()
    {
        var amount = _repaymentAmount + MORE_UaD_AMOUNT;
        if (amount > GameData.totalScore) return;

        _repaymentAmount = Math.Min(GameData.debtScore, amount);
        SetText();
    }

    public override void CursorLeft()
    {
        var amount = _repaymentAmount - MORE_UaD_AMOUNT;

        _repaymentAmount = Math.Max(0, amount);
        SetText();
    }

    void SetText()
    {
        _repaymentText.text = _repaymentAmount.ToString() + " Gold";
    }
}