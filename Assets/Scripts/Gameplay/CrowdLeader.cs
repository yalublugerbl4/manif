using UnityEngine;

[DisallowMultipleComponent]
public class CrowdLeader : MonoBehaviour
{
    [Header("Movement")]
    public float forwardSpeed = 8f;
    public float horizontalSensitivity = 0.14f;   // чувствительность по X (её меняем в инспекторе/автобилдере)
    public float clampX = 3f;                     // половина ширины дорожки

    float _targetX;
    float _dragStartX;
    bool _dragging;

    void Start()
    {
        _targetX = transform.position.x;
    }

    void Update()
    {
        // ввод: мышь/тач (перетаскивание)
        if (Input.GetMouseButtonDown(0))
        {
            _dragging = true;
            _dragStartX = Input.mousePosition.x;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            _dragging = false;
        }

        if (_dragging)
        {
            float delta = (Input.mousePosition.x - _dragStartX) / Screen.width; // -1..1
            _targetX += delta * (clampX * 2f) * horizontalSensitivity;
            _dragStartX = Input.mousePosition.x; // «съедаем» смещение
        }

        _targetX = Mathf.Clamp(_targetX, -clampX, clampX);

        // плавный X + постоянный бег вперёд
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, _targetX, 0.2f);
        pos += Vector3.forward * forwardSpeed * Time.deltaTime;
        transform.position = pos;
    }
}