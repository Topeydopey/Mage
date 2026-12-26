using Cinemachine;
using UnityEngine;

/// <summary>
/// Zooms out when the window is narrower than 16:9, so that a small or oddly shaped game window
/// never shows less of the level from left to right. Each level sets its own zoom on the virtual camera.
/// </summary>
[RequireComponent(typeof(CinemachineVirtualCamera))]
public sealed class CameraFit : MonoBehaviour
{
    private const float DesignAspect = 16f / 9f;

    private CinemachineVirtualCamera virtualCamera;
    private float designSize;

    private void Awake()
    {
        virtualCamera = GetComponent<CinemachineVirtualCamera>();
        designSize = virtualCamera.m_Lens.OrthographicSize;
    }

    private void Update()
    {
        float narrowness = DesignAspect / Camera.main.aspect;
        virtualCamera.m_Lens.OrthographicSize = designSize * Mathf.Max(1f, narrowness);
    }
}
