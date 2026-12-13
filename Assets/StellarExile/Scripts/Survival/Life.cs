using UnityEngine;

// Жизнеобеспечение: топливо, кислород и рассудок.
// Вызывается из GameRules.Tick вместо старого климата. Идёт раньше Residents
public static class Life
{
    const float FuelPerLevelPerMin = 40f;        // топливо генератора в минуту на уровень
    const float O2BasePerHour = 0.04f;           // дыхание колонии: база
    const float O2PerResidentPerHour = 0.001f;   // и на каждого жителя
    const float O2OutputPerHour = 0.2f;          // генератор на полной мощности восполняет воздух
    const float SanityGainPerHour = 0.08f;       // рассудок восстанавливается в покое
    const float SanityAirLossPerHour = 0.10f;    // падает, когда воздуха мало
    const float SanityDarkLossPerHour = 0.05f;   // и ночью без энергии

    public static void Tick(GameState s, float seconds)
    {
        float hours = seconds / 3600f;
        int level = GameRules.Level(s, GameRules.Furnace);

        // Генератор жжёт топливо. heatCover — доля нужной энергии, которую удалось покрыть
        float need = FuelPerLevelPerMin * level / 60f * seconds;
        if (level <= 0 || need <= 0f)
        {
            s.heatCover = 0f;
        }
        else
        {
            float burned = Mathf.Min(s.fuel, need);
            s.fuel -= burned;
            s.heatCover = burned / need;
        }

        // Воздух: генератор восполняет, жители дышат
        float drain = (O2BasePerHour + O2PerResidentPerHour * s.residents) * hours;
        float gain = O2OutputPerHour * s.heatCover * hours;
        s.oxygen = Mathf.Clamp01(s.oxygen + gain - drain);

        // Рассудок: нехватка воздуха и тьма без энергии его съедают, покой возвращает
        float delta;
        if (s.oxygen < SurvivalState.O2Critical) delta = -SanityAirLossPerHour;
        else if (s.heatCover < 0.5f && DayCycle.IsNight()) delta = -SanityDarkLossPerHour;
        else delta = SanityGainPerHour;
        s.sanity = Mathf.Clamp01(s.sanity + delta * hours);
    }

    // Множитель выработки. Без воздуха работа почти встаёт
    public static float ProductionMult(GameState s)
    {
        if (s.oxygen <= 0f) return 0.2f;
        bool critical = s.oxygen < SurvivalState.O2Critical || s.heatCover < SurvivalState.EnergyCritical;
        bool warning = s.oxygen < SurvivalState.O2Warning || s.heatCover < SurvivalState.EnergyWarning;
        return critical ? 0.5f : warning ? 0.8f : 1f;
    }
}
