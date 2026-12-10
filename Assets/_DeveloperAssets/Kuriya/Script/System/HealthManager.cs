
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    [Header("▼ Health")]
    [SerializeField] List<GameObject> healthobj;

    [Header("▼ Damage Effect")]
    [SerializeField] Image redOverlay;
    [SerializeField] float BLINK_SPEED = 2.0f;
    [SerializeField] float MIN_ALPHA = 0.1f;
    [SerializeField] float MAX_ALPHA = 0.4f;

    [Header("▼ Death Effect")]
    [SerializeField] float SLOW_MOTION_DURATION = 1.5f;
    [SerializeField] float SLOW_MOTION_SCALE = 0.15f;
    [SerializeField] float DEATH_FADE_DURATION = 1.5f;

    [Header("▼ Game Over")]
    [SerializeField] Text gameOverText;
    [SerializeField] float GAMEOVER_FADE_DURATION = 1.0f;

    PlayerController _player;

    bool _isDead;
    float _originalTimeScale = 1.0f;

    // =====================================================
    // 初期化
    // =====================================================

    void Start()
    {
        _player = FindAnyObjectByType<PlayerController>();

        // 赤い画面を透明にする
        if (redOverlay != null)
        {
            Color color = redOverlay.color;
            color.a = 0.0f;
            redOverlay.color = color;
        }

        // GAMEOVERを非表示にする
        if (gameOverText != null)
        {
            gameOverText.text = "GAMEOVER";

            Color color = gameOverText.color;
            color.a = 0.0f;
            gameOverText.color = color;

            gameOverText.gameObject.SetActive(false);
        }
    }

    // =====================================================
    // 更新
    // =====================================================

    void Update()
    {
        if (_player == null || _isDead)
            return;

        int health = _player.Health.Value;

        // 体力表示
        for (int i = 0; i < healthobj.Count; i++)
        {
            if (healthobj[i] != null)
                healthobj[i].SetActive(i < health);
        }

        // 死亡判定
        if (health <= 0)
        {
            StartCoroutine(DeathSequence());
            return;
        }

        // 体力が1以下なら赤く点滅
        if (health <= 1)
        {
            UpdateRedBlink();
        }
        else
        {
            ResetRedOverlay();
        }
    }

    // =====================================================
    // 赤い画面の点滅
    // =====================================================

    void UpdateRedBlink()
    {
        if (redOverlay == null)
            return;

        float blink =
            (Mathf.Sin(Time.unscaledTime * BLINK_SPEED * Mathf.PI * 2.0f) + 1.0f) * 0.5f;

        float alpha = Mathf.Lerp(
            MIN_ALPHA,
            MAX_ALPHA,
            blink
        );

        Color color = Color.red;
        color.a = alpha;

        redOverlay.color = color;
    }

    void ResetRedOverlay()
    {
        if (redOverlay == null)
            return;

        Color color = redOverlay.color;
        color.a = 0.0f;

        redOverlay.color = color;
    }

    // =====================================================
    // GAMEOVER表示
    // =====================================================

    void ShowGameOver()
    {
        if (gameOverText == null)
            return;

        gameOverText.text = "GAMEOVER";
        gameOverText.gameObject.SetActive(true);

        Color color = gameOverText.color;
        color.a = 0.0f;

        gameOverText.color = color;
    }

    void UpdateGameOver(float progress)
    {
        if (gameOverText == null)
            return;

        Color color = gameOverText.color;

        color.a = Mathf.Lerp(
            0.0f,
            1.0f,
            progress
        );

        gameOverText.color = color;
    }

    // =====================================================
    // 死亡演出
    // =====================================================

    IEnumerator DeathSequence()
    {
        _isDead = true;

        _originalTimeScale = Time.timeScale;

        // BGM停止
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopBGM();
        }

        // GAMEOVER表示開始
        ShowGameOver();

        float elapsed = 0.0f;

        float slowDuration = Mathf.Max(
            0.01f,
            SLOW_MOTION_DURATION
        );

        float fadeDuration = Mathf.Max(
            0.01f,
            DEATH_FADE_DURATION
        );

        float gameOverDuration = Mathf.Max(
            0.01f,
            GAMEOVER_FADE_DURATION
        );

        // 現在の赤い画面の濃さを取得
        float startAlpha = redOverlay != null
            ? redOverlay.color.a
            : 0.0f;

        float totalDuration = Mathf.Max(
            slowDuration,
            fadeDuration,
            gameOverDuration
        );

        while (elapsed < totalDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            // スローモーション
            float slowProgress = Mathf.Clamp01(
                elapsed / slowDuration
            );

            Time.timeScale = Mathf.Lerp(
                _originalTimeScale,
                SLOW_MOTION_SCALE,
                slowProgress
            );

            // 赤い画面をフェード
            if (redOverlay != null)
            {
                float fadeProgress = Mathf.Clamp01(
                    elapsed / fadeDuration
                );

                Color color = Color.red;

                color.a = Mathf.Lerp(
                    startAlpha,
                    1.0f,
                    fadeProgress
                );

                redOverlay.color = color;
            }

            // GAMEOVER文字をフェード
            float gameOverProgress = Mathf.Clamp01(
                elapsed / gameOverDuration
            );

            UpdateGameOver(gameOverProgress);

            yield return null;
        }

        // 画面を完全に赤くする
        if (redOverlay != null)
        {
            Color color = Color.red;
            color.a = 1.0f;

            redOverlay.color = color;
        }

        // GAMEOVERを完全表示
        UpdateGameOver(1.0f);

        // シーン遷移前に時間を通常速度へ戻す
        Time.timeScale = 1.0f;

        SceneFader.Load("StageSelectScene");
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
