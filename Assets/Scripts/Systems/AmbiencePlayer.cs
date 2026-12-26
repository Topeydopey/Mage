using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Plays a random ambience clip at a steady interval, and falls silent in the last scene.</summary>
[RequireComponent(typeof(AudioSource))]
public sealed class AmbiencePlayer : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField, Min(1f)] private float interval = 18f;

    private AudioSource audioSource;
    private float timer;

    private void Awake() => audioSource = GetComponent<AudioSource>();

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;

    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void Update()
    {
        if (IsLastScene(SceneManager.GetActiveScene()))
            return;

        timer -= Time.deltaTime;

        if (timer > 0f)
            return;

        timer = interval;
        audioSource.PlayOneShot(clips[Random.Range(0, clips.Length)]);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!IsLastScene(scene))
            return;

        audioSource.Stop();
        timer = 0f;
    }

    private static bool IsLastScene(Scene scene) =>
        scene.buildIndex == SceneManager.sceneCountInBuildSettings - 1;
}
