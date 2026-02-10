using UnityEngine;

public class TriggerTest : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Player triggered: {other.name} with tag {other.tag}");
    }
}