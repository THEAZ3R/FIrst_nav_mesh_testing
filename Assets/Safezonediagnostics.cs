using UnityEngine;

/// <summary>
/// Attach this to your SAFE ZONE to diagnose trigger issues
/// </summary>
public class SafeZoneDiagnostics : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private int triggerCount;
    [SerializeField] private string colliderInfo;

    void Start()
    {
        DiagnoseSafeZone();
    }

    void DiagnoseSafeZone()
    {
        Debug.Log("=== SAFE ZONE DIAGNOSTICS ===", this);

        // Check colliders
        Collider[] colliders = GetComponents<Collider>();
        triggerCount = colliders.Length;

        Debug.Log($"Collider Count: {triggerCount}", this);

        if (triggerCount == 0)
        {
            Debug.LogError("✗ NO COLLIDER FOUND! Add a BoxCollider or SphereCollider component!", this);
        }

        foreach (Collider col in colliders)
        {
            colliderInfo += $"{col.GetType().Name} ";
            Debug.Log($"  - {col.GetType().Name}:", this);
            Debug.Log($"      IsTrigger: {col.isTrigger} {(col.isTrigger ? "✓" : "✗ MUST BE TRUE!")}", this);
            Debug.Log($"      Enabled: {col.enabled} {(col.enabled ? "✓" : "✗")}", this);

            if (col is BoxCollider box)
            {
                Debug.Log($"      Size: {box.size}, Center: {box.center}", this);
            }
            else if (col is SphereCollider sphere)
            {
                Debug.Log($"      Radius: {sphere.radius}, Center: {sphere.center}", this);
            }
        }

        // Check layer
        Debug.Log($"SafeZone Layer: {LayerMask.LayerToName(gameObject.layer)} (Layer {gameObject.layer})", this);

        // Check position
        Debug.Log($"SafeZone Position: {transform.position}", this);
        Debug.Log($"SafeZone Active: {gameObject.activeInHierarchy}", this);

        Debug.Log("=== END DIAGNOSTICS ===", this);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"<color=green>SAFE ZONE TRIGGER ENTER:</color> Detected {other.name} with tag '{other.tag}' on layer {LayerMask.LayerToName(other.gameObject.layer)}", this);
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log($"<color=red>SAFE ZONE TRIGGER EXIT:</color> {other.name} left", this);
    }

    void OnDrawGizmos()
    {
        Collider col = GetComponent<Collider>();
        if (col == null) return;

        // Always draw in Scene view
        Gizmos.color = new Color(0, 1, 0, 0.3f);

        if (col is BoxCollider box)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(box.center, box.size);
        }
        else if (col is SphereCollider sphere)
        {
            Gizmos.DrawSphere(transform.position + sphere.center, sphere.radius);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position + sphere.center, sphere.radius);
        }
    }

    void OnDrawGizmosSelected()
    {
        // Draw a bright version when selected
        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Gizmos.color = Color.yellow;

        if (col is BoxCollider box)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(box.center, box.size);
        }
        else if (col is SphereCollider sphere)
        {
            Gizmos.DrawWireSphere(transform.position + sphere.center, sphere.radius);
        }
    }
}