using UnityEngine;

// À placer sur la racine du mannequin (qui a déjà son Ragdoll). Aucun réglage.
//
// Debout : les os sont de vrais Rigidbody, mais verrouillés (position et rotation) : le mannequin ne bouge pas du tout.
// Dès qu'un autre Rigidbody le touche (le bras), le verrou saute et la gravité s'active sur tout le corps.
// La vitesse, la masse, la direction et la force du choc sont calculées par le moteur physique.
public class MannequinImpact : MonoBehaviour
{
    private Rigidbody[] bodies;
    private bool fallen;

    void Awake()
    {
        // Un Animator actif écraserait la physique des os.
        foreach (Animator a in GetComponentsInChildren<Animator>()) a.enabled = false;

        var list = new System.Collections.Generic.List<Rigidbody>(GetComponentsInChildren<Rigidbody>());
        list.RemoveAll(rb => rb.gameObject == gameObject);
        bodies = list.ToArray();

        foreach (Rigidbody rb in bodies)
        {
            rb.isKinematic = false;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeAll; // totalement fixe jusqu'au contact
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

            var relay = rb.gameObject.AddComponent<BoneRelay>();
            relay.owner = this;
        }
    }

    public void Touched(Collision collision)
    {
        if (fallen) return;

        // Le sol n'a pas de Rigidbody : il est ignoré. Les autres os du mannequin aussi.
        Rigidbody other = collision.rigidbody;
        if (other == null || System.Array.IndexOf(bodies, other) >= 0) return;

        fallen = true;
        foreach (Rigidbody rb in bodies)
        {
            rb.constraints = RigidbodyConstraints.None;
            rb.useGravity = true;
            rb.WakeUp();
        }
    }
}

// Ajouté automatiquement sur chaque os pour relayer les contacts.
public class BoneRelay : MonoBehaviour
{
    public MannequinImpact owner;

    void OnCollisionEnter(Collision collision) { owner.Touched(collision); }
}