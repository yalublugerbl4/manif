
using System.Collections.Generic;
using UnityEngine;

// Простой менеджер отряда: раскладывает союзников рядами за лидером.
public class SimpleCrowdManager : MonoBehaviour
{
    public RunnerLeader leader;
    [Header("Ряды за лидером")]
    public int rowWidth = 5;
    public float spacingX = 0.7f;
    public float spacingZ = 0.9f;
    public float followLerp = 8f;

    readonly List<Transform> _units = new List<Transform>();
    Transform _root;

    void Awake()
    {
        _root = new GameObject("AlliesRoot").transform;
    }

    void LateUpdate()
    {
        // Чистим уничтоженные ссылки
        for (int i = _units.Count - 1; i >= 0; --i)
            if (_units[i] == null) _units.RemoveAt(i);

        if (leader == null) return;

        // Выстраиваем
        for (int i = 0; i < _units.Count; i++)
        {
            int row = i / rowWidth + 1;              // начинаем с ряда позади лидера
            int col = i % rowWidth;
            float xOff = (col - (rowWidth - 1) * 0.5f) * spacingX;
            Vector3 target = leader.transform.position + new Vector3(xOff, 0f, -row * spacingZ);

            Transform t = _units[i];
            if (t == null) continue;
            t.position = Vector3.Lerp(t.position, target, followLerp * Time.deltaTime);
        }
    }

    public void AddUnit(Transform unit)
    {
        if (unit == null) return;
        unit.tag = "Ally";
        if (unit.TryGetComponent(out Collider col)) col.isTrigger = true;
        if (unit.TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        unit.SetParent(_root, true);
        _units.Add(unit);
    }

    public bool TryLoseOne(out Transform removed)
    {
        removed = null;
        if (_units.Count == 0) return false;
        int idx = _units.Count - 1;
        removed = _units[idx];
        _units.RemoveAt(idx);
        if (removed != null) GameObject.Destroy(removed.gameObject);
        return true;
    }

    public int Count => _units.Count;
}
