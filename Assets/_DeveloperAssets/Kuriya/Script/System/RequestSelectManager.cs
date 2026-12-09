using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RequestSelectManager : StageSelectBase
{
    // 依頼の種類
    [System.Serializable]
    public class RequestItem
    {
        public int days;
        public string sceneName;
        public Text text;
    }

    [Header("依頼設定")]
    [SerializeField]
    private List<RequestItem> requestItems = new List<RequestItem>();

    [Header("所持金表示")]
    [SerializeField] private Text totalScoreText;

    [Header("文字色")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.yellow;

    [Header("文字サイズ")]
    [SerializeField] private int normalFontSize = 100;
    [SerializeField] private int selectedFontSize = 120;

    // 現在の選択位置
    private int arrowPos = 0;

    // 二重実行防止
    private bool isChangingScene = false;

    void Start()
    {
        UpdateTextColor();
        UpdateTotalScore();
    }

    // 上移動
    //public void Up(InputAction.CallbackContext ctx)
    public override void CursorUp()
    {
        //if (isChangingScene || !ctx.performed) return;
        if (isChangingScene) return;

        if (requestItems.Count == 0) return;

        arrowPos--;

        if (arrowPos < 0)
            arrowPos = requestItems.Count - 1;

        UpdateTextColor();
    }

    // 下移動
    //public void Down(InputAction.CallbackContext ctx)
    public override void CursorDown()
    {
        //if (isChangingScene || !ctx.performed) return;
        if (isChangingScene) return;

        if (requestItems.Count == 0) return;

        arrowPos++;

        if (arrowPos >= requestItems.Count)
            arrowPos = 0;

        UpdateTextColor();
    }

    // テキスト更新
    private void UpdateTextColor()
    {
        for (int i = 0; i < requestItems.Count; i++)
        {
            if (requestItems[i].text == null) continue;

            bool isSelected = (i == arrowPos);

            requestItems[i].text.color =
                isSelected ? selectedColor : normalColor;

            requestItems[i].text.fontSize =
                isSelected ? selectedFontSize : normalFontSize;
        }
    }

    // 所持金表示
    private void UpdateTotalScore()
    {
        totalScoreText.text = GameData.totalScore + " Gold";
    }

    // 決定
    //public void Submit(InputAction.CallbackContext ctx)
    public override void Interact()
    {
        //if (isChangingScene || !ctx.performed) return;
        if (isChangingScene) return;

        if (requestItems.Count == 0) return;

        ExecuteRequest(requestItems[arrowPos]);
    }

    // 依頼決定
    private void ExecuteRequest(RequestItem item)
    {
        // 選択した依頼の日数を保存
        GameData.selectedDays = item.days;

        // シーン遷移
        LoadScene(item.sceneName);
    }

    // シーン遷移
    private void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        Debug.Log(sceneName);
        isChangingScene = true;
        SceneFader.Load(sceneName);
    }
}