using UnityEngine;

// Температура колонии: тянется к цели, а цель — погода снаружи плюс тепло печи
public static class Climate
{
    public const float MaxTemp = 25f;
    public const float MinTemp = -60f;
    public const float ChillLine = -15f;  // ниже: производство падает
    public const float FrostLine = -25f;  // ниже: рост остановлен, жители гибнут
    const float DriftPerMin = 0.5f;       // градусов в минуту, с которой температура тянется к цели
    const float FuelPerLevelPerMin = 40f; // топлива в минуту на каждый уровень печи
    const float HeatBase = 8f;            // тепла от печи: база + за уровень
    const float HeatPerLevel = 4f;

    // Днём теплее (пик около 14:00), ночью холоднее (минимум около 02:00)
    public static float OutsideTemp()
    {
        var now = System.DateTime.Now;
        float hour = now.Hour + now.Minute / 60f;
        return -30f + 5f * Mathf.Sin((hour - 8f) / 24f * 2f * Mathf.PI);
    }

    public static float FurnaceHeat(int level) => level <= 0 ? 0f : HeatBase + HeatPerLevel * level;

    public static float FuelPerSec(int level) => FuelPerLevelPerMin * level / 60f;

    // Куда тянется температура прямо сейчас
    public static float TargetTemp(GameState s) =>
        Mathf.Min(MaxTemp, OutsideTemp() + FurnaceHeat(GameRules.Level(s, GameRules.Furnace)) * s.heatCover);

    public static void Tick(GameState s, float seconds)
    {
        int level = GameRules.Level(s, GameRules.Furnace);

        // Печь сжигает топливо. Если его не хватает, тепла идёт меньше
        if (level <= 0)
        {
            s.heatCover = 0f;
        }
        else
        {
            float need = FuelPerSec(level) * seconds;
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

    // Строка для вкладки «Здания»
    public static string FurnaceInfo(GameState s)
    {
        int l = GameRules.Level(s, GameRules.Furnace);
        if (l <= 0) return "Без печи колония замёрзнет";
        return "Тепло +" + Mathf.RoundToInt(FurnaceHeat(l)) + "° · топлива " +
               Mathf.RoundToInt(FuelPerLevelPerMin * l) + "/мин";
    }

    // Чинит значения старых сохранений
    public static void Normalize(GameState s)
    {
        s.heatCover = Mathf.Clamp01(s.heatCover);
        s.temperature = Mathf.Clamp(s.temperature, MinTemp, MaxTemp);
    }
}
