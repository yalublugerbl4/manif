using UnityEngine;

public class EnemyGroup : MonoBehaviour
{
    public int enemyCount = 15;
    public bool destroyOnResolve = true;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var cm = other.GetComponentInParent<CrowdManager>();
        if (!cm) return;

        int our = cm.CountTotal;
        int their = enemyCount;

        if (our > their)
        {
            cm.RemoveUnits(their);
            if (destroyOnResolve) GameObject.Destroy(gameObject);
        }
        else
        {
            cm.SetUnitsAbsolute(1);
        }
    }
}
