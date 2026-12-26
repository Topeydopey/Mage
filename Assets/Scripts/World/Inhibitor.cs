using UnityEngine;

/// <summary>Keeps linked platforms switched off until something hits it.</summary>
public sealed class Inhibitor : MonoBehaviour
{
    private static int count;

    [SerializeField] private AudioClip destroyedClip;

    public static bool AnyLeft => count > 0;

    private void OnEnable() => count++;

    private void OnDisable() => count--;

    private void OnTriggerEnter2D(Collider2D other)
    {
        AudioSource.PlayClipAtPoint(destroyedClip, transform.position);
        Destroy(gameObject);
    }
}
