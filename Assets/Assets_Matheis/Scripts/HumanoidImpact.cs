using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// À placer sur la racine du mannequin (après avoir créé le Ragdoll).
public class HumanoidImpact : MonoBehaviour
{
    [Header("Objet qui doit percuter le mannequin")]
    [Tooltip("Glisse ici l'objet (ex. l'extrémité du bras). Il lui faut un Collider, sur lui ou sur un enfant.")]
    public GameObject impactObject;

    [Header("Mannequin")]
    public Animator animator;
    [Tooltip("Rempli automatiquement si vide (rig Humanoid).")]
    public Rigidbody pelvis;

    [Header("Animation de réaction")]
    public string hitStateName = "HitReaction";
    [Range(0f, 0.5f)] public float reactionDuration = 0.1f;

    [Header("Force du choc (m/s)")]
    public float pushSpeed = 2.5f;   // tout le corps
    public float hitBoost = 2f;      // en plus, sur la partie touchée
    public float upwardLift = 0.15f; // léger soulèvement

    [Header("Événement au contact (ex. arrêt d'urgence du robot)")]
    public UnityEvent onImpact;

    private Rigidbody[] bodies;
    private readonly List<Collider> bodyColliders = new List<Collider>();
    private Collider[] impactColliders;
    private Vector3[] lastPositions;
    private Quaternion[] lastRotations;
    private Vector3[] lastCenters;
    private bool hasBeenHit;

    void Start()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();

        // Récupère les Rigidbody du Ragdoll et les fige : le mannequin reste debout.
        var list = new List<Rigidbody>(GetComponentsInChildren<Rigidbody>());
        list.RemoveAll(rb => rb.gameObject == gameObject);
        bodies = list.ToArray();

        foreach (Rigidbody rb in bodies)
        {
            rb.isKinematic = true;
            foreach (Collider c in rb.GetComponentsInChildren<Collider>())
                if (c.attachedRigidbody == rb && !bodyColliders.Contains(c))
                    bodyColliders.Add(c);
        }

        if (pelvis == null && animator != null && animator.isHuman)
        {
            Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            if (hips != null) pelvis = hips.GetComponent<Rigidbody>();
        }

        impactColliders = impactObject != null
            ? impactObject.GetComponentsInChildren<Collider>()
            : new Collider[0];

        if (bodies.Length == 0) Debug.LogWarning("Aucun Ragdoll trouvé sur le mannequin.", this);
        if (impactColliders.Length == 0) Debug.LogWarning("Impact Object vide ou sans Collider.", this);

        lastPositions = new Vector3[impactColliders.Length];
        lastRotations = new Quaternion[impactColliders.Length];
        lastCenters = new Vector3[impactColliders.Length];
        for (int i = 0; i < impactColliders.Length; i++) Memorize(i);
    }

    // LateUpdate : l'animation du robot a déjà été appliquée pour cette image.
    void LateUpdate()
    {
        if (hasBeenHit) return;

        for (int i = 0; i < impactColliders.Length; i++)
        {
            if (CheckContact(i)) return;
            Memorize(i);
        }
    }

    void Memorize(int i)
    {
        lastPositions[i] = impactColliders[i].transform.position;
        lastRotations[i] = impactColliders[i].transform.rotation;
        lastCenters[i] = impactColliders[i].bounds.center;
    }

    // Teste aussi les positions intermédiaires, pour qu'un bras rapide ne traverse pas sans être détecté.
    bool CheckContact(int i)
    {
        Collider hitter = impactColliders[i];
        if (!hitter.enabled || !hitter.gameObject.activeInHierarchy) return false;

        Vector3 movement = hitter.bounds.center - lastCenters[i];
        int steps = Mathf.Clamp(Mathf.CeilToInt(movement.magnitude / 0.03f), 1, 30);

        for (int s = 1; s <= steps; s++)
        {
            float t = (float)s / steps;
            Vector3 pos = Vector3.Lerp(lastPositions[i], hitter.transform.position, t);
            Quaternion rot = Quaternion.Slerp(lastRotations[i], hitter.transform.rotation, t);

            foreach (Collider part in bodyColliders)
            {
                if (!Physics.ComputePenetration(
                        hitter, pos, rot,
                        part, part.transform.position, part.transform.rotation,
                        out Vector3 separation, out _))
                    continue;

                // Direction du coup = direction du mouvement de l'objet.
                Vector3 direction = movement.sqrMagnitude > 0.000001f ? movement : -separation;
                Vector3 point = part.bounds.ClosestPoint(Vector3.Lerp(lastCenters[i], hitter.bounds.center, t));

                ReactToImpact(direction, point, part.attachedRigidbody);
                return true;
            }
        }
        return false;
    }

    public void ReactToImpact(Vector3 direction, Vector3 impactPoint, Rigidbody hitBody = null)
    {
        if (hasBeenHit) return;
        hasBeenHit = true;

        onImpact?.Invoke();
        StartCoroutine(ImpactSequence(direction.normalized, impactPoint, hitBody != null ? hitBody : pelvis));
    }

    IEnumerator ImpactSequence(Vector3 direction, Vector3 impactPoint, Rigidbody hitBody)
    {
        // 1. Courte animation de réaction
        if (animator != null && animator.runtimeAnimatorController != null &&
            animator.HasState(0, Animator.StringToHash(hitStateName)))
        {
            animator.CrossFadeInFixedTime(hitStateName, 0.05f, 0);
            yield return new WaitForSeconds(reactionDuration);
        }

        // 2. La physique et la gravité prennent le relais
        if (animator != null) animator.enabled = false;

        foreach (Rigidbody rb in bodies)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        yield return new WaitForFixedUpdate();

        // 3. Le choc
        Vector3 push = (direction + Vector3.up * upwardLift).normalized;

        foreach (Rigidbody rb in bodies)
            rb.AddForce(push * pushSpeed, ForceMode.VelocityChange);

        if (hitBody != null)
            hitBody.AddForceAtPosition(push * hitBoost, impactPoint, ForceMode.VelocityChange);
    }
}