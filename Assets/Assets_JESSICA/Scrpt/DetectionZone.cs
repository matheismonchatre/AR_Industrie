using UnityEngine;

public class DetectionZone : MonoBehaviour
{
    [SerializeField] private Renderer domeKuka;

    [SerializeField]
    private Color safeColor =
        new Color(0f, 1f, 0f, 0.2f);

    [SerializeField]
    private Color warningColor =
        new Color(1f, 0.65f, 0f, 0.3f);

    [SerializeField]
    private Color dangerColor =
        new Color(1f, 0f, 0f, 0.4f);

    [SerializeField] private float transitionSpeed = 2f;

    private int objectsInside = 0;
    private float transition = 0f;

    private void Start()
    {
        domeKuka.material.color = safeColor;
    }

    private void Update()
    {
        float target = objectsInside > 0 ? 1f : 0f;

        transition = Mathf.MoveTowards(
            transition,
            target,
            transitionSpeed * Time.deltaTime
        );

        if (transition <= 0.5f)
        {
            domeKuka.material.color = Color.Lerp(
                safeColor, warningColor, transition * 2f
            );
        }
        else
        {
            domeKuka.material.color = Color.Lerp(
                warningColor, dangerColor,
                (transition - 0.5f) * 2f
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        objectsInside++;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        objectsInside = Mathf.Max(0, objectsInside - 1);
    }
}