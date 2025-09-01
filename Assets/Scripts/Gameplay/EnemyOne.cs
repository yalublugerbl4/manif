using UnityEngine;

/// <summary>
/// Pink enemy that deletes one ally on contact. If no allies – hurts nothing.
/// Put a CapsuleCollider (isTrigger=true) on the enemy.
/// </summary>
[RequireComponent(typeof(CapsuleCollider))]
public class EnemyOne : MonoBehaviour
{
    void Reset()
    {
        GetComponent<CapsuleCollider>().isTrigger = true;
        gameObject.tag = "Enemy";
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other) return;
        if (!other.CompareTag("Ally")) return;

        CrowdManager mgr = Object.FindObjectOfType<CrowdManager>();
        if (mgr)
        {
            mgr.RemoveUnit(other.transform);
        }
        Destroy(gameObject);
    }
}