using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Restarts the level when the player touches an obstacle or presses restart.</summary>
public sealed class PlayerLife : MonoBehaviour
{
    [SerializeField] private InputActionReference restartAction;
    [SerializeField] private string obstacleTag = "Obstacle";

    private void OnEnable() => restartAction.action.Enable();

    private void OnDisable() => restartAction.action.Disable();

    private void Update()
    {
        if (restartAction.action.WasPressedThisFrame())
            SceneTransitionManager.Instance.RestartLevel();
    }

    // Spikes and death borders are caught by the trigger at the player's feet.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(obstacleTag))
            SceneTransitionManager.Instance.RestartLevel();
    }
}
