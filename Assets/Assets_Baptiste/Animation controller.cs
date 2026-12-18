using UnityEngine;
using UnityEngine.XR;

public class AnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [Header("Triggers")]
    [SerializeField] private string triggerA;
    [SerializeField] private string triggerB;

    [Header("Mannequin")]
    [SerializeField] private GameObject mannequinPrefab;
    [SerializeField] private GameObject mannequin;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Transform initialParent;

    private bool previousA = false;
    private bool previousB = false;

    private void Start()
    {
        initialPosition = mannequin.transform.position;
        initialRotation = mannequin.transform.rotation;
        initialParent = mannequin.transform.parent;
    }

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
                PlayAnimation(triggerA);
            }

            previousA = buttonA;
        }

        // Bouton B
        if (rightController.TryGetFeatureValue(
            CommonUsages.secondaryButton, out bool buttonB))
        {
            if (buttonB && !previousB)
            {
                PlayAnimation(triggerB);
            }

            previousB = buttonB;
        }
    }

    private void PlayAnimation(string trigger)
    {
        if (animator == null || string.IsNullOrEmpty(trigger))
            return;

        ResetMannequin();

        animator.SetTrigger(trigger);
    }

    private void ResetMannequin()
    {
        if (mannequinPrefab == null)
            return;

        // Suppression de l'ancien mannequin
        if (mannequin != null)
        {
            mannequin.SetActive(false);
            Destroy(mannequin);
        }

        // Creation d'un nouveau mannequin
        mannequin = Instantiate(
            mannequinPrefab,
            initialPosition,
            initialRotation,
            initialParent
        );
    }
}