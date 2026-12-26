using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A block the player drags with the pointer. Jumping, or touching anything, switches it off for a while.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(AudioSource))]
public sealed class DraggablePlatform : MonoBehaviour
{
    [Header("State")]
    [SerializeField] private bool startsActive;
    [SerializeField, Min(0f)] private float reactivationDelay = 3f;
    [Tooltip("Stays switched off until every inhibitor in the level is destroyed.")]
    [SerializeField] private bool blockedByInhibitors;
    [Tooltip("Hangs in the air until the inhibitors are gone, then drops.")]
    [SerializeField] private bool fallsWhenUnblocked;

    [Header("Input")]
    [SerializeField] private InputActionReference jumpAction;

    [Header("Look")]
    [SerializeField] private Color activeColor = new(0f, 0.8941177f, 1f);
    [SerializeField] private Color inactiveColor = new(0.1757743f, 0.4382874f, 0.4716981f);

    [Header("Sound")]
    [SerializeField] private AudioClip grabClip;
    [SerializeField, Range(0f, 1f)] private float grabVolume = 0.5f;
    [SerializeField] private AudioClip activateClip;
    [SerializeField, Range(0f, 1f)] private float activateVolume = 1f;
    [SerializeField] private AudioClip deactivateClip;
    [SerializeField, Range(0f, 1f)] private float deactivateVolume = 0.1f;
    [SerializeField] private AudioClip deniedClip;
    [SerializeField, Range(0f, 1f)] private float deniedVolume = 0.7f;

    // Only one platform can be held at a time, even when two overlap under the pointer.
    private static DraggablePlatform held;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private Collider2D grabArea;
    private float reactivationTimer;
    private Vector2 grabOffset;

    public bool IsActive { get; private set; }

    private bool IsBlocked => blockedByInhibitors && Inhibitor.AnyLeft;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        grabArea = GetComponent<Collider2D>();

        IsActive = startsActive;
        spriteRenderer.color = IsActive ? activeColor : inactiveColor;
    }

    private void OnDisable()
    {
        if (held == this)
            held = null;
    }

    private void Update()
    {
        if (jumpAction.action.WasPressedThisFrame())
            Deactivate();

        if (!IsActive && !IsBlocked)
            Recover();

        HandlePointer();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sound triggers are invisible, so they should not switch a platform off.
        if (!other.TryGetComponent(out SoundTrigger _))
            Deactivate();
    }

    private void Recover()
    {
        if (fallsWhenUnblocked)
            body.bodyType = RigidbodyType2D.Dynamic;

        reactivationTimer += Time.deltaTime;

        if (reactivationTimer <= reactivationDelay)
            return;

        reactivationTimer = 0f;
        IsActive = true;
        spriteRenderer.color = activeColor;
        AudioSource.PlayClipAtPoint(activateClip, transform.position, activateVolume);
    }

    private void Deactivate()
    {
        IsActive = false;
        spriteRenderer.color = inactiveColor;
        AudioSource.PlayClipAtPoint(deactivateClip, transform.position, deactivateVolume);
    }

    private void HandlePointer()
    {
        Pointer pointer = Pointer.current;

        if (pointer == null || !PointerWorld.TryGetPosition(out Vector2 pointerPosition))
            return;

        if (pointer.press.wasPressedThisFrame && held == null && grabArea.OverlapPoint(pointerPosition))
            Grab(pointerPosition);

        if (held != this)
            return;

        // Also on the frame of the release, so a stutter cannot drop the platform short of the pointer.
        if (IsActive)
            DragTo(pointerPosition + grabOffset);

        if (!pointer.press.isPressed)
            held = null;
    }

    private void Grab(Vector2 pointerPosition)
    {
        // An inactive platform can be held too: it starts following the pointer once it wakes up.
        held = this;
        grabOffset = (Vector2)transform.position - pointerPosition;

        if (IsActive)
            audioSource.PlayOneShot(grabClip, grabVolume);
        else
            AudioSource.PlayClipAtPoint(deniedClip, transform.position, deniedVolume);
    }

    private void DragTo(Vector2 position)
    {
        transform.position = new Vector3(position.x, position.y, transform.position.z);

        // Otherwise gravity keeps building up speed and the platform shoots down on release.
        if (body.bodyType == RigidbodyType2D.Dynamic)
            body.linearVelocity = Vector2.zero;
    }
}
