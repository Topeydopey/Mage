using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class LevelExitTrigger2D : MonoBehaviour
{
    [Header("Scene Loading")]
    [SerializeField] private bool loadNextScene = true;
    [SerializeField] private int sceneBuildIndex = -1;

    [Header("Trigger Rules")]
    [SerializeField] private string playerTag = "Player";

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag))
            return;

        // The transition manager ignores repeat requests, so the exit does not need to disable itself.
        if (loadNextScene)
            SceneTransitionManager.Instance.LoadNextScene();
        else
            SceneTransitionManager.Instance.LoadScene(sceneBuildIndex);
    }
}
