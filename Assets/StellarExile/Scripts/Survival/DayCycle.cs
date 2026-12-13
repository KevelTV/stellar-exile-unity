using UnityEngine;

// Цикл день/ночь: планета вращается, и свет на колонии меняется.
// Один оборот занимает CycleHours реальных часов. Офлайн-расчёт подменяет время через ClockUnix
public static class DayCycle
{
    const float CycleHours = 6f;     // длина суток колонии в реальных часах
    const float NightLevel = 0.3f;   // ниже этого уровня света — ночь

    // Момент времени для расчёта. 0 = сейчас
    public static long ClockUnix;

    // Свет дня: 0 — глубокая ночь, 1 — полдень
    public static float Daylight()
    {
        long now = ClockUnix > 0 ? ClockUnix : System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        double cycle = CycleHours * 3600.0;
        double phase = (now % cycle) / cycle;   // от 0 до 1 за один оборот
        return Mathf.Clamp01(0.5f + 0.5f * Mathf.Sin((float)(phase * 2.0 * Mathf.PI)));
    }

    public static bool IsNight() => Daylight() < NightLevel;

    // Солнце: тёплый день, холодная ночь. Вызывается раз в секунду
    public static void ApplySun(Light sun)
    {
        if (sun == null) return;
        float d = Daylight();
        sun.intensity = Mathf.Lerp(0.25f, 1.1f, d);
        sun.color = Color.Lerp(new Color(0.45f, 0.55f, 0.9f), new Color(0.82f, 0.9f, 1f), d);
    }
}
