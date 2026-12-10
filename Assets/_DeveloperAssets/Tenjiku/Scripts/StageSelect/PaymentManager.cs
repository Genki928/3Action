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
    }

    void Update()
    {
        ;
    }

    public override void Interact()
    {
        GameData.debtScore -= _repaymentAmount;
        _debtText.text = GameData.debtScore.ToString() + " Gold";
        _repaymentAmount = 0;

        if (GameData.debtScore > 0) return;

        SceneFader.Load("result");
    }

    public override void Cancel()
    {
        ;
    }

    public override void CursorUp()
    {
        _repaymentAmount = Math.Min(GameData.debtScore, _repaymentAmount + UaD_AMOUNT);
        SetText();
    }

    public override void CursorDown()
    {
        _repaymentAmount = Math.Max(0, _repaymentAmount - UaD_AMOUNT);
        SetText();
    }

    public override void CursorRight()
    {
        _repaymentAmount = Math.Min(GameData.debtScore, _repaymentAmount + MORE_UaD_AMOUNT);
        SetText();
    }

    public override void CursorLeft()
    {
        _repaymentAmount = Math.Max(0, _repaymentAmount - MORE_UaD_AMOUNT);
        SetText();
    }

    void SetText()
    {
        _repaymentText.text = _repaymentAmount.ToString() + " Gold";
    }
}