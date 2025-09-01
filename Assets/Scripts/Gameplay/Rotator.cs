using UnityEngine;

public class Rotator : MonoBehaviour
{
    public Vector3 speed = new Vector3(0,180,0);
    void Update()
    {
        transform.Rotate(speed * Time.deltaTime, Space.Self);
    }
}
