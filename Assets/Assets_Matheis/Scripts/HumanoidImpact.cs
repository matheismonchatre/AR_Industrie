using UnityEngine;

// À placer sur la racine du mannequin (avec son Ragdoll).
public class HumanoidImpact : MonoBehaviour
{
    [Header("Objet qui frappe")]
    public GameObject impactObject;
    public float detectionRadius = 0.15f;   // sphère rouge dans la scène

    [Header("Force du choc (m/s)")]
    public float pushSpeed = 4f;    // tout le corps
    public float hitBoost = 3f;     // en plus sur la partie touchée
    public float armBoost = 2f;     // en plus sur les bras
    public float upwardLift = 0.15f;

    private Rigidbody[] bodies;
    private Vector3 lastPosition;
    private bool hasBeenHit;

    void Start()
    {
        // Mannequin figé : il reste debout.
        bodies = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in bodies) rb.isKinematic = true;

        if (impactObject != null) lastPosition = impactObject.transform.position;
    }

    void LateUpdate()
    {
        if (hasBeenHit || impactObject == null) return;

        Vector3 position = impactObject.transform.position;

        // Vérifie tout le trajet depuis l'image précédente, même si l'objet va vite.
        Collider[] touched = Physics.OverlapCapsule(lastPosition, position, detectionRadius);

        foreach (Collider part in touched)
        {
            Rigidbody body = part.attachedRigidbody;
            if (body == null || System.Array.IndexOf(bodies, body) < 0) continue;

            Vector3 direction = position - lastPosition;
            if (direction == Vector3.zero) direction = body.position - position;

            Impact(direction.normalized, body);
            return;
        }

        lastPosition = position;
    }

    void Impact(Vector3 direction, Rigidbody hitBody)
    {
        hasBeenHit = true;

        // Un Animator actif empêcherait la chute.
        foreach (Animator a in GetComponentsInChildren<Animator>()) a.enabled = false;

        Vector3 push = (direction + Vector3.up * upwardLift).normalized;

        foreach (Rigidbody rb in bodies)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            float speed = pushSpeed;
            if (rb == hitBody) speed += hitBoost;
            if (rb.name.ToLower().Contains("arm")) speed += armBoost;

            rb.AddForce(push * speed, ForceMode.VelocityChange);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (impactObject == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(impactObject.transform.position, detectionRadius);
    }
}