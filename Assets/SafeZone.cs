using UnityEngine;
using System.Collections.Generic;

public class SafeZone : MonoBehaviour
{
    private static HashSet<Transform> safePlayers = new HashSet<Transform>();

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private Color gizmoColor = new Color(0, 1, 0, 0.3f);
    [SerializeField] private Color playerInZoneColor = new Color(1, 0.5f, 0, 0.5f);

    private bool playerCurrentlyInside = false;

    public static bool IsPlayerSafe(Transform player)
    {
        return player != null && safePlayers.Contains(player);
    }

    void OnTriggerEnter(Collider other)
    {
        if (showDebugLogs)
        {
            Debug.Log($"Trigger Enter detected: {other.name} with tag '{other.tag}'", this);
        }

        if (other.CompareTag("Player"))
        {
            // Add the player transform to safe players
            safePlayers.Add(other.transform);
            playerCurrentlyInside = true;

            if (showDebugLogs)
            {
                Debug.Log($"<color=green>✓ PLAYER ENTERED SAFE ZONE:</color> {other.name} (Total safe players: {safePlayers.Count})", this);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            safePlayers.Remove(other.transform);
            playerCurrentlyInside = false;

            if (showDebugLogs)
            {
                Debug.Log($"<color=red>✗ PLAYER LEFT SAFE ZONE:</color> {other.name} (Total safe players: {safePlayers.Count})", this);
            }
        }
    }

    void OnDrawGizmos()
    {
        if (!showGizmos) return;

        Collider col = GetComponent<Collider>();
        if (col == null) return;

        Gizmos.color = playerCurrentlyInside ? playerInZoneColor : gizmoColor;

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

    // Optional: Clear the static HashSet when the scene unloads
    void OnDestroy()
    {
        safePlayers.Clear();
    }
}