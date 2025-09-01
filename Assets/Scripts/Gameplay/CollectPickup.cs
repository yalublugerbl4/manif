using UnityEngine;

public class CollectPickup : MonoBehaviour
{
    public int amount = 5;
    public bool destroyOnCollect = true;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var cm = other.GetComponentInParent<CrowdManager>();
        if (!cm) return;
        cm.AddUnits(amount);
        if (destroyOnCollect) GameObject.Destroy(gameObject);
    }
}
