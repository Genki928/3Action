using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// シーン移動時にフェードアウト/フェードインを行う単体スクリプト。
/// 最初のシーンの適当なGameObjectに付けるだけで動く(Canvasやイメージは自動生成)。
/// 以降はシーンをまたいで残り続ける。
///
/// 使い方:
///   SceneFader.Load("GameScene");   // フェードアウト → 遷移 → フェードイン
///   SceneFader.Load(2);             // ビルドインデックス指定もOK
///
/// SceneManager.LoadScene を直接呼んだ場合も、遷移後のフェードインだけは自動で行う。
/// </summary>
public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance { get; private set; }

    [Header("設定")]
    [SerializeField] private float fadeOutTime = 0.5f;
    [SerializeField] private float fadeInTime = 0.5f;
    [SerializeField] private Color fadeColor = Color.black;
    [Tooltip("ゲーム起動時(最初のシーン)もフェードインする")]
    [SerializeField] private bool fadeInOnStart = true;

    private Image fadeImage;
    private Coroutine fadeRoutine;
    private bool isLoading;

    // ---------- 公開API ----------

    public static void Load(string sceneName)
    {
        GetOrCreate().StartLoad(sceneName, -1);
    }

    public static void Load(int buildIndex)
    {
        GetOrCreate().StartLoad(null, buildIndex);
    }

    // ---------- 初期化 ----------

    private static SceneFader GetOrCreate()
    {
        if (Instance == null)
        {
            // どこにも付けていない場合でも動くように自動生成
            var go = new GameObject("SceneFader");
            Instance = go.AddComponent<SceneFader>();
        }
        return Instance;
    }

    private void Awake()
    {
        // 重複防止(シーンを戻ったときに2個目が生まれないように)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildFadeCanvas();
    }

    private void Start()
    {
        if (Instance != this) return;

        // 最初のシーンのsceneLoadedは過ぎているので、ここから購読する
        SceneManager.sceneLoaded += OnSceneLoaded;

        if (fadeInOnStart)
        {
            SetAlpha(1f);
            StartFade(1f, 0f, fadeInTime);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void BuildFadeCanvas()
    {
        var canvasGo = new GameObject("FadeCanvas");
        canvasGo.transform.SetParent(transform, false);

        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767; // 常に最前面

        var imageGo = new GameObject("FadeImage");
        imageGo.transform.SetParent(canvasGo.transform, false);

        fadeImage = imageGo.AddComponent<Image>();
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
        fadeImage.raycastTarget = false;

        var rt = fadeImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // ---------- 遷移処理 ----------

    private void StartLoad(string sceneName, int buildIndex)
    {
        if (isLoading) return; // 多重呼び出し防止
        StartCoroutine(LoadRoutine(sceneName, buildIndex));
    }

    private IEnumerator LoadRoutine(string sceneName, int buildIndex)
    {
        isLoading = true;

        // フェードアウト
        yield return FadeRoutine(fadeImage.color.a, 1f, fadeOutTime);

        // 読み込み
        AsyncOperation op = sceneName != null
            ? SceneManager.LoadSceneAsync(sceneName)
            : SceneManager.LoadSceneAsync(buildIndex);

        while (!op.isDone) yield return null;

        // フェードインは OnSceneLoaded 側で開始される
        isLoading = false;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;

        // 直接 SceneManager.LoadScene された場合でも、真っ黒から始めてフェードイン
        SetAlpha(1f);
        StartFade(1f, 0f, fadeInTime);
    }

    // ---------- フェード本体 ----------

    private void StartFade(float from, float to, float duration)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeRoutine(from, to, duration));
    }

    private IEnumerator FadeRoutine(float from, float to, float duration)
    {
        // フェード中は画面操作をブロック
        fadeImage.raycastTarget = true;

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime; // timeScale=0でも動く
            SetAlpha(Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetAlpha(to);

        fadeImage.raycastTarget = to > 0f;
        fadeRoutine = null;
    }

    private void SetAlpha(float a)
    {
        var c = fadeColor;
        c.a = a;
        fadeImage.color = c;
    }
}