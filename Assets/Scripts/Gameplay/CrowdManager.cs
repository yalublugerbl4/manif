using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class CrowdManager : MonoBehaviour
{
    public CrowdLeader leader;
    public int rowWidth = 5;
    public float spacingX = 0.6f;
    public float spacingZ = 0.7f;

    readonly List<Transform> _allies = new List<Transform>();

    void Awake()
    {
        if (!leader) leader = FindFirstObjectByType<CrowdLeader>();
    }

    void Update()
    {
        // расставляем союзников «веером» за лидером
        for (int i = 0; i < _allies.Count; i++)
        {
            var t = _allies[i];
            if (!t) continue;

            int ring = Mathf.FloorToInt(Mathf.Sqrt(i + 1f));
            int ringStart = ring * ring;
            int indexInRing = i - ringStart;

            int perRow = ring * 2 + 1;
            int xIdx = (indexInRing % perRow) - ring;
            int zIdx = (indexInRing / perRow) + ring;

            Vector3 target = leader.transform.position +
                             new Vector3(xIdx * spacingX, 0f, -zIdx * spacingZ);

            t.position = Vector3.Lerp(t.position, target, 8f * Time.deltaTime);
        }
    }

    public void AddUnit(Transform unit)
    {
        if (!_allies.Contains(unit))
            _allies.Add(unit);
    }

    public void LoseUnits(int count)
    {
        for (int i = 0; i < count && _allies.Count > 0; i++)
        {
            var t = _allies[_allies.Count - 1];
            _allies.RemoveAt(_allies.Count - 1);
            if (t) Destroy(t.gameObject);
        }
    }

    public int Count => _allies.Count;
}