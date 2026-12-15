using UnityEngine;
using UnityEngine.Rendering;

// Сцена в высоком ракурсе, как у Whiteout Survival: камера сверху под углом.
// Настоящие тени отключены (дорого на среднем телефоне): их заменяют кляксы под зданиями
// и мультяшное освещение в шейдере. Положением камеры дальше управляет MapCamera
public static class SceneRig
{
    // Угол наклона камеры: 90 — строго сверху, 30 — почти горизонт. Высокий ракурс — 55–65
    public const float Pitch = 58f;
    // Поворот вокруг вертикали: 45 даёт классическую изометрию
    public const float Yaw = 45f;
    // Дистанция до центра сцены. Для ортографической камеры важна только как отступ
    public const float Distance = 30f;

    // Сглаживание краёв (MSAA): 0, 2, 4 или 8. На слабых телефонах поставь 0 или 2
    const int Antialiasing = 2;

    // Солнце нужно DayCycle: от него считается цвет времени суток
    public static Light SunLight;

    public static void Setup(Camera cam)
    {
        cam.transform.rotation = Quaternion.Euler(Pitch, Yaw, 0f);
        cam.transform.position = -cam.transform.forward * Distance;

        // Узкий диапазон глубины: даже 16-битный буфер на слабом телефоне различает слои земли.
        // Карта лежит в 20–45 единицах от камеры, звёздный фон в 60
        cam.nearClipPlane = 10f;
        cam.farClipPlane = 90f;

        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.antiAliasing = Antialiasing;

        // Общие значения для шейдера моделей. Без них (ноль) окна и иней не светились бы
        Shader.SetGlobalColor("_StellarTint", Color.white);
        Shader.SetGlobalFloat("_StellarGlow", 1f);
        Shader.SetGlobalFloat("_StellarFrost", 1f);

        SetupSun();
        SetupAmbient();
    }

    // Цвет суток красит всю сцену через общий цвет шейдера. Вызывается вместе с DayCycle.ApplySun
    public static void ApplyDayTint()
    {
        if (SunLight == null) return;
        float k = Mathf.Clamp01(SunLight.intensity / 1.1f);
        Color c = Color.Lerp(new Color(0.55f, 0.62f, 0.95f), Color.white, k) * Mathf.Lerp(0.75f, 1f, k);
        c.a = 1f;
        Shader.SetGlobalColor("_StellarTint", c);
    }

    static void SetupSun()
    {
        Light sun = null;
        foreach (var l in Object.FindObjectsOfType<Light>())
        {
            if (l.type == LightType.Directional) { sun = l; break; }
        }
        if (sun == null) sun = new GameObject("Sun").AddComponent<Light>();

        sun.type = LightType.Directional;
        sun.color = new Color(0.82f, 0.9f, 1f);
        sun.intensity = 1.1f;
        sun.shadows = LightShadows.None;
        sun.transform.rotation = Quaternion.Euler(55f, -35f, 0f);
        SunLight = sun;
    }

    static void SetupAmbient()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.14f, 0.17f, 0.25f);
    }
}
