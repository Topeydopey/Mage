using System.Collections;
using UnityEngine;

/// <summary>Comes loose and falls when a fireball hits it.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public sealed class DestructibleBlock : MonoBehaviour
{
    [SerializeField] private string fireballTag = "Fireball";
    [Tooltip("How long the block falls through everything before it becomes solid again. 0 = always solid.")]
    [SerializeField, Min(0f)] private float ghostTime;
    [SerializeField] private Collider2D solidCollider;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(fireballTag))
            return;

        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

        if (ghostTime > 0f)
            StartCoroutine(FallThrough());
    }

    private IEnumerator FallThrough()
    {
        solidCollider.enabled = false;
        yield return new WaitForSeconds(ghostTime);
        solidCollider.enabled = true;
    }
}
