using UnityEngine;
using UnityEngine.UI;

// Панель выживания во вкладке «База»: воздух, энергия, рассудок, жители и одна подсказка
public class SurvivalView : MonoBehaviour
{
    Text[] lines;
    VitalBars vitalBars;   // 0 — воздух, 1 — энергия, 2 — рассудок, 3 — жители, 4 — подсказка

    public static SurvivalView Create(Transform parent)
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var rt = Fx.UI("Survival", parent);
        Fx.Stretch(rt);
        var view = rt.gameObject.AddComponent<SurvivalView>();
        view.vitalBars = VitalBars.Create(rt);
        float[] ys = { -370f, -425f, -480f, -535f, -590f };
        int[] sizes = { 36, 28, 28, 24, 24 };
        view.lines = new Text[ys.Length];
        for (int i = 0; i < ys.Length; i++)
            view.lines[i] = MakeLine(rt, font, sizes[i], ys[i]);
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

    public void Set(GameState s, Vitals v)
    {
        vitalBars.Apply(v);
        lines[0].text = "Воздух " + Pct(v.Oxygen) + "  ·  " + LevelName(v.OxygenLevel);
        lines[0].color = TintOf(v.OxygenLevel);

        lines[1].text = "Энергия " + Pct(v.Energy) + "  ·  " + LevelName(v.EnergyLevel);
        lines[1].color = TintOf(v.EnergyLevel);

        lines[2].text = "Рассудок " + Pct(v.Sanity) + "  ·  " + LevelName(v.SanityLevel);
        lines[2].color = TintOf(v.SanityLevel);

        int perHour = Mathf.RoundToInt(s.residents * Residents.GoldPerResidentPerHour * Life.ProductionMult(s));
        lines[3].text = "Жители " + s.residents + " / " + Residents.Cap(s) + "  ·  +" + perHour + " золота/ч";
        lines[3].color = Fx.Cyan;

        string advice = Advice(s, v);
        lines[4].text = advice ?? "";
        lines[4].color = v.OxygenLevel == VitalLevel.Critical ? Fx.Red : Fx.Amber;
    }

    static string Advice(GameState s, Vitals v)
    {
        if (GameRules.Level(s, GameRules.Furnace) <= 0) return "Построй генератор: без энергии воздух не восполняется";
        if (v.Energy < SurvivalState.EnergyCritical) return "Энергии мало: прокачай добычу топлива";
        if (v.OxygenLevel == VitalLevel.Critical) return "Воздух на исходе! Жители задыхаются";
        if (v.OxygenLevel == VitalLevel.Warning) return "Воздух падает: восстанови энергию";
        if (v.SanityLevel == VitalLevel.Critical) return "Рассудок на краю: держи колонию в свете";
        if (s.residents >= Residents.Cap(s)) return "Жильё полное: построй жилой блок";
        return null;
    }

    static string Pct(float x) => Mathf.RoundToInt(x * 100f) + "%";

    static string LevelName(VitalLevel l) =>
        l == VitalLevel.Ok ? "норма" : l == VitalLevel.Warning ? "внимание" : "критично";

    static Color TintOf(VitalLevel l) =>
        l == VitalLevel.Ok ? Fx.Cyan : l == VitalLevel.Warning ? Fx.Amber : Fx.Red;
}
