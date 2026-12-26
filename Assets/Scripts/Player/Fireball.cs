using UnityEngine;

/// <summary>Flies in a straight line and burns out shortly after touching something.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public sealed class Fireball : MonoBehaviour
{
    // The sprite is drawn pointing roughly down, and is mirrored relative to its flight direction.
    private const float SpriteAngleOffset = 280f - 180f;

    [SerializeField] private float speed = 15f;
    [Tooltip("The fireball keeps flying this long after a hit, so it can break through several blocks.")]
    [SerializeField, Min(0f)] private float burnOutTime = 0.1f;
    [Tooltip("Removes shots that never hit anything.")]
    [SerializeField, Min(0f)] private float maxLifetime = 6f;
    [SerializeField] private AudioClip hitClip;

    private bool hasHit;

    private void Start() => Destroy(gameObject, maxLifetime);

    public void Launch(Vector2 direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0f, 0f, angle + SpriteAngleOffset);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sound triggers are invisible, so nothing should explode against them.
        if (hasHit || other.TryGetComponent(out SoundTrigger _))
            return;

        hasHit = true;
        AudioSource.PlayClipAtPoint(hitClip, transform.position);
        Destroy(gameObject, burnOutTime);
    }
}
