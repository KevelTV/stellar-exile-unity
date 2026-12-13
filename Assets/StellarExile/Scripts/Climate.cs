using UnityEngine;

// Температура колонии: тянется к цели, а цель — погода снаружи плюс тепло печи
public static class Climate
{
    public const float MaxTemp = 25f;
    public const float MinTemp = -60f;
    public const float ChillLine = -15f;  // ниже: производство падает
    public const float FrostLine = -25f;  // ниже: рост остановлен, жители гибнут
    const float DriftPerMin = 0.5f;       // градусов в минуту, с которой температура тянется к цели
    const float FuelPerLevelPerMin = 4f;  // топлива в минуту на каждый уровень печи

    // Днём теплее (пик около 14:00), ночью холоднее (минимум около 02:00)
    public static float OutsideTemp()
    {
        var now = System.DateTime.Now;
        float hour = now.Hour + now.Minute / 60f;
        return -30f + 5f * Mathf.Sin((hour - 8f) / 24f * 2f * Mathf.PI);
    }

    public static float FurnaceHeat(int level) => level <= 0 ? 0f : 6f + 3f * level;

    public static float FuelPerSec(int level) => FuelPerLevelPerMin * level / 60f;

    // Куда тянется температура прямо сейчас
    public static float TargetTemp(GameState s) =>
        Mathf.Min(MaxTemp, OutsideTemp() + FurnaceHeat(s.furnaceLevel) * s.heatCover);

    public static void Tick(GameState s, float seconds)
    {
        // Печь сжигает топливо. Если его не хватает, тепла идёт меньше
        if (s.furnaceLevel <= 0)
        {
            s.heatCover = 0f;
        }
        else
        {
            float need = FuelPerSec(s.furnaceLevel) * seconds;
            float burned = Mathf.Min(s.fuel, need);
            s.fuel -= burned;
            s.heatCover = need > 0f ? burned / need : 0f;
        }

        float step = DriftPerMin / 60f * seconds;
        s.temperature = Mathf.MoveTowards(s.temperature, TargetTemp(s), step);
    }

    // Множитель производства от температуры
    public static float ProductionMult(float t) => t >= ChillLine ? 1f : t >= FrostLine ? 0.7f : 0.4f;

    public static string Stage(float t) =>
        t >= 0f ? "ТЕПЛО" : t >= ChillLine ? "ПРОХЛАДНО" : t >= FrostLine ? "МОРОЗ" : "ЛЮТЫЙ МОРОЗ";

    // Чинит значения старых сохранений
    public static void Normalize(GameState s)
    {
        s.furnaceLevel = Mathf.Max(0, s.furnaceLevel);
        s.heatCover = Mathf.Clamp01(s.heatCover);
        s.temperature = Mathf.Clamp(s.temperature, MinTemp, MaxTemp);
    }
}
