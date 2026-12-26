using UnityEngine;

/// <summary>Plays a sound once when the player walks through.</summary>
[RequireComponent(typeof(Collider2D))]
public sealed class SoundTrigger : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [Tooltip("Play from the player's own Audio Source instead of from a place in the world.")]
    [SerializeField] private bool playOnPlayer;
    [Tooltip("Where the sound comes from, relative to this trigger.")]
    [SerializeField] private Vector3 soundOffset;

    private bool hasPlayed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // The player has two colliders, so this can be called twice in the same step.
        if (hasPlayed || !other.CompareTag(playerTag))
            return;

        hasPlayed = true;

        if (playOnPlayer && other.TryGetComponent(out AudioSource playerAudio))
            playerAudio.PlayOneShot(clip, volume);
        else
            AudioSource.PlayClipAtPoint(clip, transform.position + soundOffset, volume);

        Destroy(gameObject);
    }
}
