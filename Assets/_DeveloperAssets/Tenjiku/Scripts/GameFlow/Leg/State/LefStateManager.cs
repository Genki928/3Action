
using System;
using System.Collections;
using UnityEngine;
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

    [Header("▼ Phase")]
    [SerializeField] float _raidTimerLimit = 0.0f;
    [SerializeField] float _exploringTimerLimit = 0.0f;
    [SerializeField] int _phase = 0;
    [SerializeField] int MAX_DAY;
    [SerializeField] Text text;

    [Header("▼ Clear Effect")]
    [SerializeField] Image clearOverlay;
    [SerializeField] Text clearText;

    [Header("▼ Clear Settings")]
    [SerializeField] float SLOW_MOTION_DURATION = 1.5f;
    [SerializeField] float SLOW_MOTION_SCALE = 0.15f;
    [SerializeField] float CLEAR_FADE_DURATION = 1.5f;
    [SerializeField] float TEXT_FADE_DURATION = 1.0f;
    [SerializeField] float CLEAR_DISPLAY_DURATION = 2.0f;

    // クリア状態
    bool _isClearing = false;

    // 時間管理
    float _originalTimeScale = 1.0f;

    // --- イベント ---
    public event Action OnExploreStarted;
    public event Action OnExploreFinished;
    public event Action OnRaidStarted;
    public event Action OnRaidFinished;
    public event Action OnResultStarted;
    public event Action OnResultFinished;

    // --- イベント通知 ---
    public void NotifyExploreStarted() => OnExploreStarted?.Invoke();
    public void NotifyExploreFinished() => OnExploreFinished?.Invoke();
    public void NotifyRaidStarted() => OnRaidStarted?.Invoke();
    public void NotifyRaidFinished() => OnRaidFinished?.Invoke();
    public void NotifyResultStarted() => OnResultStarted?.Invoke();
    public void NotifyResultFinished() => OnResultFinished?.Invoke();

    // =====================================================
    // 初期化
    // =====================================================

    void Start()
    {
        // ステート追加
        _states.Add(() => new ExploringState());
        _states.Add(() => new RaidState());

        // イベント登録
        OnRaidFinished += FinishedMessage;

        // 依頼日設定
        MAX_DAY = GameData.selectedDays;

        // クリアUI初期化
        InitializeClearUI();

        // 処理開始
        StartState(this);
    }

    void Update()
    {
        if (_isClearing) return;
        if (_isPaused) return;

        _currentState.Execute(this);

        // 最終日の襲撃終了
        if (Phase >= MAX_DAY)
        {
            StartFinalClear();
            return;
        }

        TextUpdata();
    }

    // =====================================================
    // 日数管理
    // =====================================================

    public void FinishedMessage()
    {
        Debug.Log($"( Phase.{++_phase} Finished )");
    }

    // =====================================================
    // 入力
    // =====================================================

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (_isClearing) return;

        _currentState.Interact(this);
    }

    // =====================================================
    // UI更新
    // =====================================================

    void TextUpdata()
    {
        if (text == null) return;

        text.text = $"{Phase + 1}日目";
    }

    /// <summary>
    /// クリアUI初期化
    /// </summary>
    void InitializeClearUI()
    {
        // 黒い画面を透明にする
        if (clearOverlay != null)
        {
            Color color = Color.black;
            color.a = 0.0f;
            clearOverlay.color = color;
        }

        // 依頼完了を非表示にする
        if (clearText != null)
        {
            clearText.text = "依頼完了";

            Color color = clearText.color;
            color.a = 0.0f;
            clearText.color = color;
        }
    }

    // =====================================================
    // クリア開始
    // =====================================================

    void StartFinalClear()
    {
        if (_isClearing) return;

        _isClearing = true;

        _originalTimeScale = Time.timeScale;

        Debug.Log("MISSION COMPLETE!");

        StartCoroutine(ClearSequence());
    }

    // =====================================================
    // クリア演出
    // =====================================================

    IEnumerator ClearSequence()
    {
        // BGM停止
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopBGM();
        }

        float elapsed = 0.0f;

        float slowDuration = Mathf.Max(0.01f, SLOW_MOTION_DURATION);
        float fadeDuration = Mathf.Max(0.01f, CLEAR_FADE_DURATION);
        float textDuration = Mathf.Max(0.01f, TEXT_FADE_DURATION);

        float totalDuration = Mathf.Max(
            slowDuration,
            fadeDuration,
            textDuration
        );

        // 初期状態
        if (clearOverlay != null)
        {
            Color color = Color.black;
            color.a = 0.0f;
            clearOverlay.color = color;
        }

        if (clearText != null)
        {
            clearText.text = "依頼完了";

            Color color = clearText.color;
            color.a = 0.0f;
            clearText.color = color;
        }

        // 演出開始
        while (elapsed < totalDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            // ---------------------------------
            // スローモーション
            // ---------------------------------

            float slowProgress = Mathf.Clamp01(
                elapsed / slowDuration
            );

            Time.timeScale = Mathf.Lerp(
                _originalTimeScale,
                SLOW_MOTION_SCALE,
                slowProgress
            );

            // ---------------------------------
            // 画面暗転
            // ---------------------------------

            if (clearOverlay != null)
            {
                float fadeProgress = Mathf.Clamp01(
                    elapsed / fadeDuration
                );

                Color color = Color.black;

                color.a = Mathf.Lerp(
                    0.0f,
                    1.0f,
                    fadeProgress
                );

                clearOverlay.color = color;
            }

            // ---------------------------------
            // 依頼完了テキスト
            // ---------------------------------

            if (clearText != null)
            {
                float textProgress = Mathf.Clamp01(
                    elapsed / textDuration
                );

                Color color = clearText.color;

                color.a = Mathf.Lerp(
                    0.0f,
                    1.0f,
                    textProgress
                );

                clearText.color = color;
            }

            yield return null;
        }

        // ---------------------------------
        // 演出終了時の状態固定
        // ---------------------------------

        Time.timeScale = SLOW_MOTION_SCALE;

        if (clearOverlay != null)
        {
            Color color = Color.black;
            color.a = 1.0f;
            clearOverlay.color = color;
        }

        if (clearText != null)
        {
            Color color = clearText.color;
            color.a = 1.0f;
            clearText.color = color;
        }

        // 表示を維持
        yield return new WaitForSecondsRealtime(
            CLEAR_DISPLAY_DURATION
        );

        // 時間を通常速度に戻す
        Time.timeScale = 1.0f;

        // リザルトへ
        SceneFader.Load("result");
    }

    // =====================================================
    // 終了処理
    // =====================================================

    void OnDestroy()
    {
        // 時間が遅いまま残らないようにする
        Time.timeScale = 1.0f;
    }
}
