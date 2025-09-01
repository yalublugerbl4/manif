using UnityEngine;

public class FinishZone : MonoBehaviour
{
    public ParticleSystem confetti;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        var leader = other.GetComponent<CrowdLeader>();
        if (leader) leader.enabled = false;

        var root = other.transform.parent ? other.transform.parent : other.transform;
        foreach (var d in root.GetComponentsInChildren<SimpleDancer>(true))
            d.StartDance();

        if (confetti) confetti.Play();
    }
}
