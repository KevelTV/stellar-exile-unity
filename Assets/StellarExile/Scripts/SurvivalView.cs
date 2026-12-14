using UnityEngine;
using UnityEngine.UI;

// Показатели выживания на вкладке «База»: компактная карточка слева под шапкой
// (воздух, энергия, рассудок), жители справа и одна подсказка под карточкой.
// Всё прижато к краям, чтобы карта в центре оставалась свободной
public class SurvivalView : MonoBehaviour
{
    const float TopH = 170f;                 // высота шапки HUD
    const float PanelW = 430f, PanelH = 170f;
    const float RowStep = 52f, RowStart = 34f;

    Text[] rows = new Text[3];
    Text residents, advice;
    VitalBars bars;

    public static SurvivalView Create(Transform parent)
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var rt = Fx.UI("Survival", parent);
        Fx.Stretch(rt);
        var view = rt.gameObject.AddComponent<SurvivalView>();

        // Карточка с тремя строками
        var panel = Fx.UI("Vitals", rt);
        Anchor(panel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -TopH - 70f), new Vector2(PanelW, PanelH));
        var bg = panel.gameObject.AddComponent<Image>();
        bg.color = new Color(0.03f, 0.06f, 0.11f, 0.62f);
        bg.raycastTarget = false;

        var ys = new float[3];
        for (int i = 0; i < 3; i++)
        {
            ys[i] = RowStart + i * RowStep;
            view.rows[i] = MakeText(panel, font, 26, TextAnchor.MiddleLeft);
            Anchor(view.rows[i].rectTransform, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(16f, -ys[i]), new Vector2(250f, 44f));
        }
        view.bars = VitalBars.Create(panel, 270f, 140f, ys);

        // Жители: справа под шапкой
        view.residents = MakeText(rt, font, 26, TextAnchor.MiddleRight);
        Anchor(view.residents.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -TopH - 70f), new Vector2(520f, 44f));

        // Подсказка под карточкой, не шире левой половины экрана
        view.advice = MakeText(rt, font, 24, TextAnchor.UpperLeft);
        view.advice.horizontalOverflow = HorizontalWrapMode.Wrap;
        Anchor(view.advice.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -TopH - 70f - PanelH - 10f), new Vector2(620f, 90f));
        return view;
    }

    static Text MakeText(Transform parent, Font font, int size, TextAnchor align)
    {
        var t = Fx.UI("Text", parent).gameObject.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    static void Anchor(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    public void Set(GameState s, Vitals v)
    {
        bars.Apply(v);
        Row(rows[0], "ВОЗДУХ", v.Oxygen, v.OxygenLevel);
        Row(rows[1], "ЭНЕРГИЯ", v.Energy, v.EnergyLevel);
        Row(rows[2], "РАССУДОК", v.Sanity, v.SanityLevel);

        int perHour = Mathf.RoundToInt(s.residents * Residents.GoldPerResidentPerHour * Life.ProductionMult(s));
        residents.text = "ЖИТЕЛИ " + s.residents + "/" + Residents.Cap(s) + "  ·  +" + perHour + " зол./ч";
        residents.color = Fx.Cyan;

        string tip = Advice(s, v);
        advice.text = tip ?? "";
        advice.color = v.OxygenLevel == VitalLevel.Critical ? Fx.Red : Fx.Amber;
    }

    static void Row(Text t, string name, float value, VitalLevel level)
    {
        t.text = name + " " + Mathf.RoundToInt(value * 100f) + "%" + (level == VitalLevel.Critical ? " !" : "");
        t.color = TintOf(level);
    }

    static string Advice(GameState s, Vitals v)
    {
        if (GameRules.Level(s, GameRules.Furnace) <= 0) return "Построй печь: без неё воздух не восполняется";
        if (v.Energy < SurvivalState.EnergyCritical) return "Энергии мало: прокачай добычу топлива";
        if (v.OxygenLevel == VitalLevel.Critical) return "Воздух на исходе! Жители задыхаются";
        if (v.OxygenLevel == VitalLevel.Warning) return "Воздух падает: восстанови энергию";
        if (v.SanityLevel == VitalLevel.Critical) return "Рассудок на краю: держи колонию в свете";
        if (s.residents >= Residents.Cap(s)) return "Жильё полное: построй жилой блок";
        return null;
    }

    static Color TintOf(VitalLevel l) =>
        l == VitalLevel.Ok ? Fx.Cyan : l == VitalLevel.Warning ? Fx.Amber : Fx.Red;
}
