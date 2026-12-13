using UnityEngine;
using UnityEngine.Rendering;

// Сцена в высоком ракурсе, как у Whiteout Survival:
// камера сверху, один мягкий свет с тенями и тёмная плита под колонией
public static class SceneRig
{
    // Угол наклона камеры: 90 — строго сверху, 30 — почти горизонт. Высокий ракурс — 55–65
    public const float Pitch = 58f;
    // Поворот вокруг вертикали: 45 даёт классическую изометрию
    public const float Yaw = 45f;
    // Дистанция до центра сцены. Для ортографической камеры важна только как отступ
    public const float Distance = 30f;
    // Дальше этой дистанции тени не рисуются: экономим видеопамять на телефоне
    public const float ShadowDistance = 30f;
    // Сторона плиты под колонией. Не больше ~10: иначе плита закрывает весь экран и космос за ней не виден
    public const float DeckSize = 10f;
    public static Light SunLight;   // ссылка на солнце для смены дня и ночи

    // Ссылка на солнце: смена дня и ночи (DayCycle) меняет его яркость и цвет

    public static void Setup(Camera cam)
    {
        cam.transform.rotation = Quaternion.Euler(Pitch, Yaw, 0f);
        cam.transform.position = Vector3.zero - cam.transform.forward * Distance;

        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowDistance = ShadowDistance;
        QualitySettings.shadowResolution = ShadowResolution.Medium;

        SetupSun();
        SetupAmbient();
        BuildDeck();
    }

    // Один направленный свет, холодный, как свет звезды. Если на сцене уже есть Directional Light, используем его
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
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.75f;
        sun.transform.rotation = Quaternion.Euler(55f, -35f, 0f);
        SunLight = sun;
    }

    // Фоновый свет: тёмно-синий, чтобы тени не были чёрными
    static void SetupAmbient()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.14f, 0.17f, 0.25f);
    }

    // Плита обшивки: на неё падают тени от модулей
    static void BuildDeck()
    {
        var deck = GameObject.CreatePrimitive(PrimitiveType.Plane);
        deck.name = "WreckDeck";
        deck.transform.position = Vector3.zero;
        deck.transform.localScale = new Vector3(DeckSize / 10f, 1f, DeckSize / 10f);   // Plane стандартно 10×10
        Object.Destroy(deck.GetComponent<Collider>());         // коллайдер не нужен: по плите не тапают
        deck.GetComponent<Renderer>().sharedMaterial = Models.Mat(new Color(0.12f, 0.15f, 0.2f));
    }
}
