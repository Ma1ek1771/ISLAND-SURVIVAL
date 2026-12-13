
using UnityEngine;

public class BuildingPreview : MonoBehaviour
{
    public Camera playerCamera;
    public float buildDistance = 5f;
    public LayerMask groundLayer;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    public bool TryGetBuildPosition(out Vector3 position)
    {
        position = Vector3.zero;

        if (playerCamera == null)
            return false;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, buildDistance, groundLayer))
        {
            position = hit.point;
            return true;
        }

        return false;
    }
}
