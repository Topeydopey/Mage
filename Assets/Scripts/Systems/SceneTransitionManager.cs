using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Fades to black, loads a scene, and fades back in.</summary>
public sealed class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("Fade UI")]
    [SerializeField] private GameObject fadeRoot;
    [SerializeField] private CanvasGroup fadeGroup;

    [Header("Changing Level")]
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.35f;
    [SerializeField, Min(0f)] private float fadeInDuration = 0.35f;

    [Header("Restarting")]
    [Tooltip("Kept short so that retrying after a death is quick.")]
    [SerializeField, Min(0f)] private float restartFadeDuration = 0.2f;

    private Coroutine fade;

    /// <summary>True from the moment a scene is requested until it has loaded.</summary>
    public bool IsLoading { get; private set; }

    private void Awake()
    {
        Instance = this;
        fadeGroup.interactable = false;
        fadeGroup.blocksRaycasts = false;
        SetAlpha(1f);
    }

    private void Start() => FadeIn(fadeInDuration);

    public void LoadNextScene() => LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

    public void LoadFirstScene() => LoadScene(0);

    public void LoadScene(int buildIndex) => Load(buildIndex, fadeOutDuration, fadeInDuration);

    public void RestartLevel() =>
        Load(SceneManager.GetActiveScene().buildIndex, restartFadeDuration, restartFadeDuration);

    private void Load(int buildIndex, float outDuration, float inDuration)
    {
        if (IsLoading)
            return;

        if (buildIndex < 0 || buildIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"There is no scene with build index {buildIndex}. Check the scene list in Build Profiles.");
            return;
        }

        StartCoroutine(LoadRoutine(buildIndex, outDuration, inDuration));
    }

    private IEnumerator LoadRoutine(int buildIndex, float outDuration, float inDuration)
    {
        IsLoading = true;

        // Reaching an exit while the level is still fading in has to win over that fade.
        if (fade != null)
            StopCoroutine(fade);

        yield return FadeTo(1f, outDuration);
        yield return SceneManager.LoadSceneAsync(buildIndex);

        IsLoading = false;
        FadeIn(inDuration);
    }

    private void FadeIn(float duration) => fade = StartCoroutine(FadeTo(0f, duration));

    private IEnumerator FadeTo(float target, float duration)
    {
        float start = fadeGroup.alpha;

        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            SetAlpha(Mathf.Lerp(start, target, elapsed / duration));
            yield return null;
        }

        SetAlpha(target);
    }

    private void SetAlpha(float alpha)
    {
        fadeGroup.alpha = alpha;
        fadeRoot.SetActive(alpha > 0f);
    }
}
