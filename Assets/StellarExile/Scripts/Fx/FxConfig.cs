using UnityEngine;

// Все числа фона в одном месте. Чтобы настроить, создай ассет:
// правый клик в Assets/StellarExile/Resources → Create → Stellar → FX Config, назови FxConfig.
// Без ассета игра использует значения по умолчанию из этого файла
[CreateAssetMenu(menuName = "Stellar/FX Config", fileName = "FxConfig")]
public class FxConfig : ScriptableObject
{
    [Header("Лимиты")]
    [Tooltip("Максимум объектов фона. На слабых телефонах поставь 200")]
    public int MaxBackdropSprites = 400;

    [Header("Звёздный параллакс")]
    [Tooltip("Количество звёзд по слоям: дальний, средний, ближний")]
    public int FarStars = 260;
    public int MidStars = 130;
    public int NearStars = 40;
    [Tooltip("Доля сдвига камеры, которую повторяет слой: 0 — стоит, 1 — как ближний план")]
    public float FarFactor = 0.1f;
    public float MidFactor = 0.3f;
    public float NearFactor = 0.6f;
    [Tooltip("Скорость дрейфа звёзд, единиц в секунду")]
    public float StarDrift = 0.15f;
    public float FarStarSize = 0.03f;
    public float MidStarSize = 0.05f;
    public float NearStarSize = 0.08f;
    [Range(0f, 1f)] public float StarAlpha = 0.8f;

    [Header("Туманность")]
    [Range(0f, 1f)] public float NebulaAlpha = 0.18f;
    [Tooltip("Насколько туманность отстаёт при сдвиге камеры")]
    public float NebulaFactor = 0.05f;

    [Header("Обломки ковчега")]
    public int Debris = 6;
    [Tooltip("Скорость дрейфа обломков, единиц в секунду")]
    public float DebrisSpeed = 0.3f;
    [Tooltip("Максимальное вращение, градусов в секунду")]
    public float DebrisSpin = 8f;
    public float DebrisMinSize = 0.4f;
    public float DebrisMaxSize = 1.1f;
    public float DebrisFactor = 0.2f;

    [Header("Планета")]
    public float PlanetRadius = 2.2f;
    [Tooltip("Положение планеты в координатах фона. Если мешает HUD, сдвинь")]
    public Vector2 PlanetPosition = new Vector2(1.7f, 3.6f);
    [Tooltip("Скорость дыхания, радиан в секунду")]
    public float PulseSpeed = 1.2f;
    [Tooltip("Размах дыхания: 0.08 означает ±8% к размеру")]
    public float PulseAmount = 0.08f;
    [Range(0f, 1f)] public float GlowAlpha = 0.35f;

    [Header("Палитра")]
    public Color Cyan = new Color(0.2f, 0.95f, 1f);
    public Color ElectricBlue = new Color(0.2f, 0.45f, 1f);
    public Color AlarmOrange = new Color(1f, 0.5f, 0.1f);
    public Color Red = new Color(1f, 0.2f, 0.2f);
    public Color Metal = new Color(0.42f, 0.48f, 0.55f);
}
