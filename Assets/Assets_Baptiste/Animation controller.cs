using UnityEngine;
using UnityEngine.XR;

public class AnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [Header("Triggers")]
    [SerializeField] private string triggerA;
    [SerializeField] private string triggerB;

    private bool previousA = false;
    private bool previousB = false;

    private void Update()
    {
        InputDevice rightController =
            InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        // Bouton A
        if (rightController.TryGetFeatureValue(
            CommonUsages.primaryButton, out bool buttonA))
        {
            if (buttonA && !previousA)
            {
                if (animator != null && !string.IsNullOrEmpty(triggerA))
                {
                    animator.SetTrigger(triggerA);
                }
            }

            previousA = buttonA;
        }

        // Bouton B
        if (rightController.TryGetFeatureValue(
            CommonUsages.secondaryButton, out bool buttonB))
        {
            if (buttonB && !previousB)
            {
                if (animator != null && !string.IsNullOrEmpty(triggerB))
                {
                    animator.SetTrigger(triggerB);
                }
            }

            previousB = buttonB;
        }
    }
}