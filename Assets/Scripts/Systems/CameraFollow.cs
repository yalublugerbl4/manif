using UnityEngine;

/// <summary> Simple smooth follow camera with adjustable offset. </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 7f, -10f);
    public float smooth = 6f;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        // Slight tilt forward to see further down the track
        Vector3 lookPoint = target.position + Vector3.forward * 6f;
        transform.LookAt(lookPoint);
    }
}