using UnityEngine;

// Text stays at its scene position, facing the gameplay camera as it follows the ship.
public class WorldSpaceHint : MonoBehaviour
{
    [SerializeField] private Camera viewCamera;

    private void Start()
    {
        if (viewCamera == null) viewCamera = Camera.main;
        FaceCamera();
    }

    private void LateUpdate() => FaceCamera();

    private void FaceCamera()
    {
        if (viewCamera != null) transform.rotation = viewCamera.transform.rotation;
    }
}
