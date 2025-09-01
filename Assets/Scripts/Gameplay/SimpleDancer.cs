using UnityEngine;

public class SimpleDancer : MonoBehaviour
{
    public float bobAmplitude = 0.2f;
    public float bobSpeed = 3f;
    public float swayAngle = 12f;
    public float swaySpeed = 2f;
    public bool autoStartOnEnable = false;

    Vector3 basePos;
    bool dancing;
    float seed;

    void Awake()
    {
        basePos = transform.localPosition;
        seed = Random.value * 10f;
    }

    void OnEnable()
    {
        if (autoStartOnEnable) StartDance();
    }

    void Update()
    {
        if (!dancing) return;
        float t = Time.time + seed;
        float y = Mathf.Sin(t * bobSpeed) * bobAmplitude;
        float angle = Mathf.Sin(t * swaySpeed) * swayAngle;
        transform.localPosition = basePos + new Vector3(0, y, 0);
        transform.localRotation = Quaternion.Euler(0, angle, 0);
    }

    public void StartDance()
    {
        basePos = transform.localPosition;
        dancing = true;
    }
}
