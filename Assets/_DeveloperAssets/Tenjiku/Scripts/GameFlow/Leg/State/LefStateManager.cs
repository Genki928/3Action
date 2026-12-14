using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class LegStateManager : StateManagerBase<LegStateManager, IExploringState>
{
    // --- プロパティ ---
    public IExploringState State => _currentState;
    public int Phase => _phase;
    public float Ratio => _currentState.Ratio;
    public float ExploringTimerLimit => _exploringTimerLimit;
    public float RaidTimerLimit => _raidTimerLimit;

    // --- フィールド ---
    // フェーズ
    [SerializeField] float _raidTimerLimit = 0.0f;
    [SerializeField] float _exploringTimerLimit = 0.0f;
    [SerializeField] int _phase = 0;
    [SerializeField] Text text;

    // --- イベント ---
    public event Action OnExploreStarted;
    public event Action OnExploreFinished;
    public event Action OnRaidStarted;
    public event Action OnRaidFinished;
    public event Action OnResultStarted;
    public event Action OnResultFinished;

    // --- メソッド ---
    public void NotifyExploreStarted() => OnExploreStarted?.Invoke();
    public void NotifyExploreFinished() => OnExploreFinished?.Invoke();
    public void NotifyRaidStarted() => OnRaidStarted?.Invoke();
    public void NotifyRaidFinished() => OnRaidFinished?.Invoke();
    public void NotifyResultStarted() => OnResultStarted?.Invoke();
    public void NotifyResultFinished() => OnResultFinished?.Invoke();

    //定数
    [SerializeField] int MAX_DAY;

    void Start()
    {
        // ステート追加
        _states.Add(() => new ExploringState());
        _states.Add(() => new RaidState());
        //_states.Add(() => new PhaseResultState());

        OnRaidFinished += FinishedMessage;

        //依頼日設定
        MAX_DAY = GameData.selectedDays;

        // 処理開始
        StartState(this);

    }

    void Update()
    {
        if (_isPaused) return;

        _currentState.Execute(this);
        
        if(Phase >= MAX_DAY)
        {
            Debug.Log("移行");
            SceneManager.LoadScene("result");
        }
        TextUpdata();
    }

    public void FinishedMessage()
    {
        Debug.Log($"( Phase.{++_phase} Finished )");
    }

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        _currentState.Interact(this);
    }

    void TextUpdata()
    {
        if (text == null) return;

        text.text = $"{Phase+1}日目";
    }
}