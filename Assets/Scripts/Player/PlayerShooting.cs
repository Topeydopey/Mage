using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Aims at the pointer, draws the rune, then casts a fireball.</summary>
[RequireComponent(typeof(AudioSource))]
public sealed class PlayerShooting : MonoBehaviour
{
    private static readonly int FireTrigger = Animator.StringToHash("Fire");

    [SerializeField] private InputActionReference fireAction;

    [Header("Casting")]
    [SerializeField] private Fireball fireballPrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Animator runes;
    [Tooltip("Time the rune takes to draw before the fireball appears.")]
    [SerializeField, Min(0f)] private float castTime = 1.2f;
    [SerializeField, Min(0f)] private float cooldown = 0.7f;

    [Header("Sound")]
    [SerializeField] private AudioClip castClip;
    [SerializeField, Range(0f, 1f)] private float castVolume = 0.3f;
    [SerializeField] private AudioClip fireClip;
    [SerializeField, Range(0f, 1f)] private float fireVolume = 0.1f;

    private AudioSource audioSource;
    private float cooldownTimer;
    private bool isCasting;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        cooldownTimer = cooldown;
    }

    private void OnEnable()
    {
        fireAction.action.Enable();
        isCasting = false;
    }

    private void OnDisable() => fireAction.action.Disable();

    private void Update()
    {
        Aim();

        if (isCasting)
            return;

        cooldownTimer -= Time.deltaTime;

        if (cooldownTimer <= 0f && fireAction.action.WasPressedThisFrame())
            StartCoroutine(Cast());
    }

    private void Aim()
    {
        if (!PointerWorld.TryGetPosition(out Vector2 pointer))
            return;

        Vector2 direction = pointer - (Vector2)transform.position;
        transform.eulerAngles = new Vector3(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }

    private IEnumerator Cast()
    {
        isCasting = true;
        runes.SetTrigger(FireTrigger);
        audioSource.PlayOneShot(castClip, castVolume);

        yield return new WaitForSeconds(castTime);

        // Aim is read when the rune finishes, so the shot can still be adjusted while casting.
        Fireball fireball = Instantiate(fireballPrefab, muzzle.position, Quaternion.identity);
        fireball.Launch(transform.right);
        audioSource.PlayOneShot(fireClip, fireVolume);

        cooldownTimer = cooldown;
        isCasting = false;
    }
}
