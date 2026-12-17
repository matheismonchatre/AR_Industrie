using UnityEngine;

public class DetectionZone : MonoBehaviour
{
    public Renderer domeKuka;
    [SerializeField] Camera _mainCamera;

    private Color originalCamColor;

    private Color originalDomeColor;
    public Color dangerColor = Color.red;

    private int objectsInside = 0;

    private void Start()
    {
        domeKuka.material.color = originalDomeColor;
        originalCamColor = _mainCamera.backgroundColor;
    }

    private void OnTriggerEnter(Collider other)
    {
        objectsInside++;
        UpdateDomeColor();
        UpdateCamColor();
    }

    private void OnTriggerExit(Collider other)
    {
        objectsInside = Mathf.Max(0, objectsInside - 1);
        UpdateDomeColor();
        UpdateCamColor();
    }

    private void UpdateDomeColor()
    {
        domeKuka.material.color =
            objectsInside > 0 ? dangerColor : originalDomeColor;
    }

    private void UpdateCamColor()
    {
        _mainCamera.backgroundColor =
            objectsInside > 0 ? dangerColor : originalCamColor;
    }
}
