using UnityEngine;
using UnityEngine.UI;

public class UIProgress : MonoBehaviour
{
    public Transform player;
    public Transform finish;
    public Slider slider;
    public float startZ;
    public float finishZ;

    void Update()
    {
        if (!player || !finish || !slider) return;
        float t = Mathf.InverseLerp(startZ, finishZ, player.position.z);
        slider.value = Mathf.Clamp01(t);
    }
}
