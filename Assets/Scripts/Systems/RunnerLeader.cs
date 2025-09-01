
using UnityEngine;

// Автобег вперёд + плавный drag влево/вправо
public class RunnerLeader : MonoBehaviour
{
    [Header("Speed")]
    public float forwardSpeed = 7f;
    [Tooltip("Чувствительность горизонтального смещения (0.008..0.02).")]
    public float horizontalSensitivity = 0.012f;
    [Tooltip("Половина доступной ширины движения по оси X.")]
    public float clampX = 3f;

    float _dragStartX;
    float _playerStartX;
    bool _drag;

    void Update()
    {
        // авто‑движение вперёд
        transform.position += Vector3.forward * (forwardSpeed * Time.deltaTime);

        // ввод мышью/тач
        if (Input.GetMouseButtonDown(0))
        {
            _drag = true;
            _dragStartX = Input.mousePosition.x;
            _playerStartX = transform.position.x;
        }
        if (Input.GetMouseButtonUp(0)) _drag = false;

        if (_drag)
        {
            float delta = (Input.mousePosition.x - _dragStartX) * horizontalSensitivity;
            float newX = Mathf.Clamp(_playerStartX + delta, -clampX, clampX);
            var p = transform.position;
            p.x = Mathf.Lerp(p.x, newX, 12f * Time.deltaTime);
            transform.position = p;
        }
    }
}
