using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>Shows a hint at the start of a level, then slowly fades it out.</summary>
[RequireComponent(typeof(TMP_Text))]
public sealed class FadingHint : MonoBehaviour
{
    [SerializeField, Min(0f)] private float delay = 1f;
    [SerializeField, Min(0f)] private float fadeDuration = 7.5f;

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(delay);
        GetComponent<TMP_Text>().CrossFadeAlpha(0f, fadeDuration, ignoreTimeScale: false);
    }
}
