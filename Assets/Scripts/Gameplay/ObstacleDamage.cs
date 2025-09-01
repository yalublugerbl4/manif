using UnityEngine;

public class ObstacleDamage : MonoBehaviour
{
    public int damage = 6;
    public bool destroyOnHit = false;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var cm = other.GetComponentInParent<CrowdManager>();
        if (!cm) return;
        cm.RemoveUnits(damage);
        if (destroyOnHit) GameObject.Destroy(gameObject);
    }
}
