using UnityEngine;
using UnityEngine.XR;

public class CameraSwitch : MonoBehaviour
{
    [SerializeField] private Camera vrCamera;
    [SerializeField] private Camera fixedCamera;

    private bool useFixedCamera = false;
    private bool previousButtonState = false;

    private void Start()
    {
        vrCamera.enabled = true;
        fixedCamera.enabled = false;
    }

    private void Update()
    {
        InputDevice leftController =
            InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);

        if (leftController.TryGetFeatureValue(
            CommonUsages.secondaryButton, out bool buttonPressed))
        {
            if (buttonPressed && !previousButtonState)
            {
                SwitchCamera();
            }

            previousButtonState = buttonPressed;
        }
    }

    private void SwitchCamera()
    {
        useFixedCamera = !useFixedCamera;

        vrCamera.enabled = !useFixedCamera;
        fixedCamera.enabled = useFixedCamera;
    }
}