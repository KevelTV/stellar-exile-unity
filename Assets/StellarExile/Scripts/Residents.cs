using UnityEngine;

// Жители: растут до лимита жилья, работают и задыхаются без воздуха
public static class Residents
{
    public const int BaseHousing = 20;
    public const int HousingPerLevel = 15;
    public const float GoldPerResidentPerHour = 1f;

    const float GrowthBasePerHour = 6f;
    const float GrowthPerResidentPerHour = 0.1f;
    const float SuffocationDeathPerHour = 0.08f;  // доля жителей в час при нулевом воздухе

    public static int Cap(GameState s) => BaseHousing + HousingPerLevel * GameRules.Level(s, GameRules.Housing);

    public static void Tick(GameState s, float seconds)
    {
        float hours = seconds / 3600f;
        int cap = Cap(s);

        if (s.oxygen <= 0f)
        {
            // Воздуха нет: рост встал, часть жителей задыхается.
            // coldAcc здесь накапливает дробные потери, название осталось от старой версии
            s.growthAcc = 0f;
            s.coldAcc += s.residents * SuffocationDeathPerHour * hours;
            int dead = Mathf.Min(s.residents, Mathf.FloorToInt(s.coldAcc));
            s.coldAcc -= dead;
            s.residents -= dead;
        }
        else
        {
            s.coldAcc = 0f;
            if (s.residents < cap && s.oxygen >= SurvivalState.O2Warning)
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

        // Золото: жители работают, нехватка воздуха и энергии снижает выход
        if (s.residents > 0)
        {
            s.goldAcc += s.residents * GoldPerResidentPerHour * Life.ProductionMult(s) * hours;
            int gold = Mathf.FloorToInt(s.goldAcc);
            s.gold += gold;
            s.goldAcc -= gold;
        }
    }

    public static void Normalize(GameState s)
    {
        s.residents = Mathf.Clamp(s.residents, 0, Cap(s));
        s.growthAcc = Mathf.Max(0f, s.growthAcc);
        s.goldAcc = Mathf.Max(0f, s.goldAcc);
        s.coldAcc = Mathf.Max(0f, s.coldAcc);
    }
}
