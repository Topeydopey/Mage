using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Briefly slows down time when the player asks for it.</summary>
[RequireComponent(typeof(AudioSource))]
public sealed class SlowMotion : MonoBehaviour
{
    [SerializeField] private InputActionReference slowMotionAction;
    [SerializeField, Range(0.05f, 1f)] private float slowTimeScale = 0.2f;
    [Tooltip("Measured in slowed-down time: 0.7 at a time scale of 0.2 lasts 3.5 real seconds.")]
    [SerializeField, Min(0f)] private float duration = 0.7f;
    [SerializeField] private AudioClip slowDownClip;

    private AudioSource audioSource;
    private Coroutine routine;

    private void Awake() => audioSource = GetComponent<AudioSource>();

    private void OnEnable() => slowMotionAction.action.Enable();

    private void OnDisable()
    {
        slowMotionAction.action.Disable();

        // Dying or finishing the level mid-effect must not leave the next scene in slow motion.
        routine = null;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (routine == null && slowMotionAction.action.WasPressedThisFrame())
            routine = StartCoroutine(SlowDown());
    }

    private IEnumerator SlowDown()
    {
        Time.timeScale = slowTimeScale;
        audioSource.PlayOneShot(slowDownClip);

        yield return new WaitForSeconds(duration);

        Time.timeScale = 1f;
        routine = null;
    }
}
