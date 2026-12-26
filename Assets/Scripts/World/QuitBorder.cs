using UnityEngine;

/// <summary>The drop at the end of the game: falling into it quits.</summary>
public sealed class QuitBorder : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag(playerTag))
            return;

        // Quitting in a browser only freezes the page, so the web version loops back to the start.
        if (Application.platform == RuntimePlatform.WebGLPlayer || Application.isEditor)
            SceneTransitionManager.Instance.LoadFirstScene();
        else
            Application.Quit();
    }
}
