using UnityEngine;

/// <summary>
/// Attach this to your PLAYER to diagnose collision issues
/// </summary>
public class PlayerDiagnostics : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private string currentTag;
    [SerializeField] private int colliderCount;
    [SerializeField] private string colliderTypes;

    void Start()
    {
        DiagnosePlayer();
    }

    void DiagnosePlayer()
    {
        Debug.Log("=== PLAYER DIAGNOSTICS ===", this);

        // Check tag
        currentTag = gameObject.tag;
        Debug.Log($"Player Tag: '{currentTag}' - {(currentTag == "Player" ? "✓ CORRECT" : "✗ WRONG - Should be 'Player'")}", this);

        // Check colliders
        Collider[] colliders = GetComponents<Collider>();
        colliderCount = colliders.Length;
        Debug.Log($"Collider Count: {colliderCount}", this);

        foreach (Collider col in colliders)
        {
            Debug.Log($"  - {col.GetType().Name}: IsTrigger={col.isTrigger}, Enabled={col.enabled}", this);
            colliderTypes += col.GetType().Name + " ";
        }

        // Check CharacterController
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null)
        {
            Debug.Log($"✓ CharacterController found: Enabled={cc.enabled}, Radius={cc.radius}, Height={cc.height}", this);
        }
        else
        {
            Debug.LogError("✗ CharacterController NOT FOUND!", this);
        }

        // Check layer
        Debug.Log($"Player Layer: {LayerMask.LayerToName(gameObject.layer)} (Layer {gameObject.layer})", this);

        Debug.Log("=== END DIAGNOSTICS ===", this);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"<color=cyan>PLAYER TRIGGER ENTER:</color> Hit {other.name} on layer {LayerMask.LayerToName(other.gameObject.layer)}", this);
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log($"<color=cyan>PLAYER TRIGGER EXIT:</color> Left {other.name}", this);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"<color=yellow>PLAYER COLLISION ENTER:</color> Hit {collision.gameObject.name}", this);
    }

    void Update()
    {
        // Visual indicator
        if (Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log($"Player Position: {transform.position}", this);
        }
    }
}