using UnityEngine;

/// <summary>
/// Put this on "neutral" capsules. When Player or Ally touches,
/// convert to Ally (blue) and add into CrowdManager.
/// </summary>
[RequireComponent(typeof(CapsuleCollider))]
public class JoinAllyOnTouch : MonoBehaviour
{
    public Color allyColor = new Color(0.2f, 0.6f, 1f, 1f);

    void Reset()
    {
        var col = GetComponent<CapsuleCollider>();
        col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other) return;
        if (!other.CompareTag("Player") && !other.CompareTag("Ally")) return;

        // Find leader's manager
        CrowdManager mgr = Object.FindObjectOfType<CrowdManager>();
        if (!mgr) return;

        // Visual color
        var r = GetComponentInChildren<Renderer>();
        if (r) r.material.color = allyColor;

        gameObject.tag = "Ally";
        mgr.AddUnit(transform);
    }
}