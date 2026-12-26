using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Converts the mouse, pen or touch position to world space.</summary>
public static class PointerWorld
{
    public static bool TryGetPosition(out Vector2 worldPosition)
    {
        Pointer pointer = Pointer.current;
        Camera camera = Camera.main;

        if (pointer == null || camera == null)
        {
            worldPosition = default;
            return false;
        }

        // The camera tilts a little as it sways, so follow its line of sight down to the level at z = 0.
        // Otherwise everything lands slightly beside the cursor.
        Ray ray = camera.ScreenPointToRay(pointer.position.ReadValue());
        worldPosition = ray.GetPoint(-ray.origin.z / ray.direction.z);
        return true;
    }
}
