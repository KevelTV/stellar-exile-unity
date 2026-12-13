using UnityEngine;

// Жители: растут до лимита жилья, приносят золото и гибнут на сильном морозе
public static class Residents
{
    public const int BaseHousing = 20;
    public const int HousingPerLevel = 15;
    public const float GoldPerResidentPerHour = 1f;

    const float GrowthBasePerHour = 6f;
    const float GrowthPerResidentPerHour = 0.1f;
    const float ColdDeathPerHour = 0.05f;   // доля жителей в час ниже FrostLine

    public static int Cap(GameState s) => BaseHousing + HousingPerLevel * GameRules.Level(s, GameRules.Housing);

    public static void Tick(GameState s, float seconds)
    {
        float hours = seconds / 3600f;
        int cap = Cap(s);

        if (s.temperature < Climate.FrostLine)
        {
            // Мороз: рост остановлен, часть жителей гибнет
            s.growthAcc = 0f;
            s.coldAcc += s.residents * ColdDeathPerHour * hours;
            int dead = Mathf.Min(s.residents, Mathf.FloorToInt(s.coldAcc));
            s.coldAcc -= dead;
            s.residents -= dead;
        }
        else
        {
            s.coldAcc = 0f;
            if (s.residents < cap)
            {
                s.growthAcc += (GrowthBasePerHour + GrowthPerResidentPerHour * s.residents) * hours;
                int born = Mathf.Min(cap - s.residents, Mathf.FloorToInt(s.growthAcc));
                s.growthAcc -= born;
                s.residents += born;
            }
            else
            {
                s.growthAcc = 0f;
            }
        }

        // Золото: жители работают, холод снижает выход
        if (s.residents > 0)
        {
            s.goldAcc += s.residents * GoldPerResidentPerHour * Climate.ProductionMult(s.temperature) * hours;
            int gold = Mathf.FloorToInt(s.goldAcc);
            s.gold += gold;
            s.goldAcc -= gold;
        }
    }

    // Чинит значения старых сохранений. Вызывается после изменения размера buildings
    public static void Normalize(GameState s)
    {
        s.residents = Mathf.Clamp(s.residents, 0, Cap(s));
        s.growthAcc = Mathf.Max(0f, s.growthAcc);
        s.goldAcc = Mathf.Max(0f, s.goldAcc);
        s.coldAcc = Mathf.Max(0f, s.coldAcc);
    }
}
