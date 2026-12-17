using UnityEngine;

public class FixedCameraPosition : MonoBehaviour
{
    private Vector3 fixedPosition;

    private void Start()
    {
        fixedPosition = transform.position;
    }

    private void LateUpdate()
    {
        transform.position = fixedPosition;
    }
}