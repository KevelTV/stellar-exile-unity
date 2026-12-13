using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Vector3 basePos;
    float strength, duration, timeLeft;

    void Start() => basePos = transform.position;

    public void Shake(float power = 0.15f, float time = 0.3f)
    {
        strength = power;
        duration = timeLeft = time;
    }

    void LateUpdate()
    {
        if (timeLeft <= 0f) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            transform.position = basePos;
            return;
        }
        Vector2 o = Random.insideUnitCircle * strength * (timeLeft / duration); // затухание
        transform.position = basePos + transform.right * o.x + transform.up * o.y;
    }
}
