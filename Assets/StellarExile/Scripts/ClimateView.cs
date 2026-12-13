using UnityEngine;
using UnityEngine.UI;

// Панель климата во вкладке «База»: температура, жители и подсказка
public class ClimateView : MonoBehaviour
{
    Text tempText, residentsText, adviceText;

    public static ClimateView Create(Transform parent)
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var rt = Fx.UI("Climate", parent);
        Fx.Stretch(rt);
        var view = rt.gameObject.AddComponent<ClimateView>();
        view.tempText = MakeLine(rt, font, 36, -370f);
        view.residentsText = MakeLine(rt, font, 28, -425f);
        view.adviceText = MakeLine(rt, font, 24, -480f);
        return view;
    }

    static Text MakeLine(RectTransform parent, Font font, int size, float y)
    {
        var rt = Fx.UI("Line", parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(1000f, 50f);

        var t = rt.gameObject.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    public void Set(GameState s)
    {
        tempText.text = TempLine(s);
        tempText.color = Tint(s.temperature);
        residentsText.text = ResidentsLine(s);

        string advice = Climate.Advice(s);
        adviceText.text = advice ?? "";
        adviceText.color = s.temperature < Climate.FrostLine ? Fx.Red : Fx.Amber;
    }

    public static Color Tint(float t) =>
        t >= 0f ? Fx.Amber : t >= Climate.ChillLine ? Fx.Cyan : t >= Climate.FrostLine ? Fx.Hex(0x64B5F6) : Fx.Red;

    static string TempLine(GameState s)
    {
        int l = GameRules.Level(s, GameRules.Furnace);
        string furnace =
            l <= 0 ? "печи нет" :
            s.heatCover <= 0f ? "печь без топлива" :
            s.heatCover < 1f ? "печь греет вполсилы" : "печь греет";
        return Climate.Stage(s.temperature) + " " + Mathf.RoundToInt(s.temperature) + "° · " + furnace;
    }

    static string ResidentsLine(GameState s)
    {
        float mult = Climate.ProductionMult(s.temperature);
        int perHour = Mathf.RoundToInt(s.residents * Residents.GoldPerResidentPerHour * mult);
        string cold = mult < 1f ? "  ·  холод −" + Mathf.RoundToInt((1f - mult) * 100f) + "%" : "";
        return "Жители " + s.residents + " / " + Residents.Cap(s) +
               "  ·  +" + perHour + " золота/ч" + cold;
    }
}
