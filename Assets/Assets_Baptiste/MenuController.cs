using UnityEngine;
using UnityEngine.XR;

public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject menu;

    private bool previousButtonState = false;

    private void Start()
    {
        menu.SetActive(false);
    }

    private void Update()
    {
        InputDevice leftController =
            InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);

        if (leftController.TryGetFeatureValue(
            CommonUsages.primaryButton, out bool buttonPressed))
        {
            if (buttonPressed && !previousButtonState)
            {
                menu.SetActive(!menu.activeSelf);
            }

            previousButtonState = buttonPressed;
        }
    }
}