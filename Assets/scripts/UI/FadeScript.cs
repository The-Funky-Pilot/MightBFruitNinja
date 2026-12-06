using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    public static float fadeDuration = 0.5f;

    private static SceneFader instance;
    private CanvasGroup group;
    private bool busy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("SceneFader");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SceneFader>();
        instance.Build();
    }

    private void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;   // draw above everything

        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 1f;            // start black, fades in when the first scene loads
        group.blocksRaycasts = false;

        GameObject imgObj = new GameObject("Black");
        imgObj.transform.SetParent(transform, false);
        Image img = imgObj.AddComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = false;

        RectTransform rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(FadeIn());
    }

    // ---------- Public API ----------

    public static void LoadScene(string sceneName)
    {
        if (instance == null || instance.busy) return;
        instance.StartCoroutine(instance.LoadRoutine(sceneName));
    }

    public static void Reload()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public static void Quit()
    {
        if (instance == null || instance.busy) return;
        instance.StartCoroutine(instance.QuitRoutine());
    }

    // ---------- Routines ----------

    private IEnumerator LoadRoutine(string sceneName)
    {
        busy = true;
        group.blocksRaycasts = true;   // stop clicks during the fade
        yield return Fade(0f, 1f);

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
        // OnSceneLoaded starts the fade back in
    }

    private IEnumerator FadeIn()
    {
        yield return Fade(1f, 0f);
        group.blocksRaycasts = false;
        busy = false;
    }

    private IEnumerator QuitRoutine()
    {
        busy = true;
        group.blocksRaycasts = true;
        yield return Fade(0f, 1f);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;   // works even when Time.timeScale = 0
            group.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }
        group.alpha = to;
    }
}