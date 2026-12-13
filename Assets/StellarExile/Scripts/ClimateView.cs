using UnityEngine;

// Как климат выглядит в интерфейсе: цвет и строки для вкладки «База»
public static class ClimateView
{
    public static Color Tint(float t) =>
        t >= 0f ? Fx.Amber : t >= Climate.ChillLine ? Fx.Cyan : t >= Climate.FrostLine ? Fx.Hex(0x64B5F6) : Fx.Red;

    public static string Line(GameState s)
    {
        string furnace =
            s.furnaceLevel <= 0 ? "печи нет" :
            s.heatCover <= 0f ? "печь без топлива" :
            s.heatCover < 1f ? "печь греет частично" : "печь греет";
        return Climate.Stage(s.temperature) + " " + Mathf.RoundToInt(s.temperature) + "°  ·  " + furnace;
    }

    public static string ResidentsLine(GameState s)
    {
        float perHour = s.residents * Residents.GoldPerResidentPerHour * Climate.ProductionMult(s.temperature);
        return "Жители " + s.residents + " / " + Residents.Cap(s) +
               "  ·  +" + Mathf.RoundToInt(perHour) + " золота/ч";
    }
}
