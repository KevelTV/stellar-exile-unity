using UnityEngine;

// Тряска камеры. Сама камеру не двигает: считает смещение, а MapCamera прибавляет его к позиции.
// Поэтому тряска работает и когда карту тянут пальцем
public class CameraShake : MonoBehaviour
{
    float strength, duration, timeLeft;

    // Текущее смещение камеры от тряски
    public Vector3 Offset { get; private set; }

    public void Shake(float power = 0.15f, float time = 0.3f)
    {
        strength = power;
        duration = timeLeft = time;
    }

    void Update()
    {
        if (timeLeft <= 0f) { Offset = Vector3.zero; return; }
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) { Offset = Vector3.zero; return; }
        Vector2 o = Random.insideUnitCircle * strength * (timeLeft / duration);   // затухание
        Offset = transform.right * o.x + transform.up * o.y;
    }
}
