using UnityEngine;

/// Процедурная "бегущая" анимация для PrimitiveStickman.
[RequireComponent(typeof(PrimitiveStickman))]
public class SimpleRunner : MonoBehaviour
{
    public float speed = 6f;           // частота шага
    public float swing = 45f;          // угол размаха
    public float bob = 0.05f;          // подпрыгивание корпуса
    public bool alwaysAnimate = true;

    PrimitiveStickman _sm;
    Vector3 baseBodyPos;

    void Awake()
    {
        _sm = GetComponent<PrimitiveStickman>();
        baseBodyPos = _sm.parts.body.localPosition;
    }

    void Update()
    {
        float t = Time.time * speed;

        if (_sm.parts.armL) _sm.parts.armL.localRotation = Quaternion.Euler(swing * Mathf.Sin(t), 0, 0);
        if (_sm.parts.armR) _sm.parts.armR.localRotation = Quaternion.Euler(-swing * Mathf.Sin(t), 0, 0);
        if (_sm.parts.legL) _sm.parts.legL.localRotation = Quaternion.Euler(-swing * Mathf.Sin(t), 0, 0);
        if (_sm.parts.legR) _sm.parts.legR.localRotation = Quaternion.Euler(swing * Mathf.Sin(t), 0, 0);

        if (_sm.parts.body) _sm.parts.body.localPosition = baseBodyPos + new Vector3(0, bob * (1f + Mathf.Sin(t*2f)), 0);
    }
}
