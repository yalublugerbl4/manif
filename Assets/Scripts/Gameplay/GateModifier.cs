using UnityEngine;

public class GateModifier : MonoBehaviour
{
    public enum Op { Add, Subtract, Multiply, Divide }
    public Op operation = Op.Add;
    public float value = 10f;
    public bool destroyOnUse = true;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var cm = other.GetComponentInParent<CrowdManager>();
        if (!cm) return;

        int total = cm.CountTotal;
        int result = total;

        switch (operation)
        {
            case Op.Add:      result = total + Mathf.RoundToInt(value); break;
            case Op.Subtract: result = total - Mathf.RoundToInt(value); break;
            case Op.Multiply: result = Mathf.RoundToInt(total * value); break;
            case Op.Divide:   result = Mathf.RoundToInt(total / Mathf.Max(1f, value)); break;
        }

        cm.SetUnitsAbsolute(Mathf.Max(1, result));
        if (destroyOnUse) gameObject.SetActive(false);
    }
}
