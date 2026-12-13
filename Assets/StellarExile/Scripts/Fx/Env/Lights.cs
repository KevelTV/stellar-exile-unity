using UnityEngine;

// Свет колонии: тёплые лампы при энергии, тусклые мигающие аварийные без неё.
// Мощность плавно догоняет цель, поэтому свет включается, а не щёлкает
public class EnvLights : MonoBehaviour
{
    const int MaxLamps = 3;             // больше точечных источников мобильный GPU не потянет
    const float RampPerSec = 0.5f;      // доля света в секунду: полный свет за 2 секунды
    const float LampRange = 4.5f;
    const float LampIntensity = 1.6f;
    const float EmergencyFloor = 0.25f; // аварийный свет, когда энергии нет
    const float NightBoost = 0.6f;      // ночью лампы ярче

    static readonly Color Warm = new Color(1f, 0.93f, 0.8f);

    Light[] lamps;
    float power;
    float target;
    float nightBoost;
    float flicker;          // сила мерцания: 0 — ровно, 1 — сильные провалы
    float time;
    Color tint = Warm;
    Color goalTint = Warm;

    public static EnvLights Create(Vector3[] spots)
    {
        var env = new GameObject("EnvLights").AddComponent<EnvLights>();
        env.lamps = new Light[Mathf.Min(MaxLamps, spots.Length)];
        for (int i = 0; i < env.lamps.Length; i++)
        {
            var go = new GameObject("Lamp" + i);
            go.transform.SetParent(env.transform, false);
            go.transform.position = spots[i] + Vector3.up * 0.8f;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = LampRange;
            l.shadows = LightShadows.None;   // тени у ламп выключены, экономим GPU
            env.lamps[i] = l;
        }
        return env;
    }

    // Вызывается раз в секунду из GameBootstrap
    public void Apply(Vitals v)
    {
        target = EmergencyFloor + (1f - EmergencyFloor) * v.Energy;
        flicker = v.EnergyLevel == VitalLevel.Critical ? 1f : v.EnergyLevel == VitalLevel.Warning ? 0.35f : 0f;
        goalTint = v.EnergyLevel == VitalLevel.Critical ? Fx.Amber : Warm;
        nightBoost = DayCycle.IsNight() ? NightBoost : 0f;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        time += dt;
        power = Mathf.MoveTowards(power, target, RampPerSec * dt);   // плавное включение
        tint = Color.Lerp(tint, goalTint, dt * 2f);

        for (int i = 0; i < lamps.Length; i++)
        {
            // Мерцание: шум даёт редкие провалы яркости, у каждой лампы свои
            float n = Mathf.PerlinNoise(time * 7f, i * 3.1f);
            float k = 1f - flicker * Mathf.Clamp01(n - 0.5f) * 2f;
            Light l = lamps[i];
            l.color = tint;
            l.intensity = (LampIntensity + nightBoost) * power * k;
        }
    }
}
