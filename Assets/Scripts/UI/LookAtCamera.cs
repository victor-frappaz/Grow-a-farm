using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Camera mainCamera;

    private enum LookAtMode
    {
        LookAt,
        LookAtInverted,
        CameraForward,
        CameraForwardInverted
    }

    [SerializeField] private LookAtMode lookAtMode;
    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        switch (lookAtMode)
        {
            case LookAtMode.LookAt:
                transform.LookAt(mainCamera.transform.position);
                break;
            case LookAtMode.LookAtInverted:
                transform.LookAt(2 * transform.position - mainCamera.transform.position);
                break;
            case LookAtMode.CameraForward:
                transform.forward = mainCamera.transform.forward; ;
                break;
            case LookAtMode.CameraForwardInverted:
                transform.forward = -mainCamera.transform.forward; ;
                break;
        }
    }
}
