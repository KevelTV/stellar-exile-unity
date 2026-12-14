using UnityEngine;
using UnityEngine.UI;

// Три компактных индикатора: воздух, энергия, рассудок. Лежат внутри карточки выживания
public class VitalBars : MonoBehaviour
{
    readonly Image[] fills = new Image[3];

    // rowY: сдвиг каждой полоски от верха карточки вниз, x: отступ слева
    public static VitalBars Create(RectTransform panel, float x, float width, float[] rowY)
    {
        var bars = panel.gameObject.AddComponent<VitalBars>();
        for (int i = 0; i < bars.fills.Length; i++)
            bars.fills[i] = MakeBar(panel, "Bar" + i, x, -rowY[i], width);
        return bars;
    }

    static Image MakeBar(RectTransform parent, string name, float x, float y, float width)
    {
        var bgRt = Fx.UI(name + "Background", parent);
        bgRt.anchorMin = bgRt.anchorMax = new Vector2(0f, 1f);
        bgRt.pivot = new Vector2(0f, 0.5f);
        bgRt.anchoredPosition = new Vector2(x, y);
        bgRt.sizeDelta = new Vector2(width, 14f);

        var bg = bgRt.gameObject.AddComponent<Image>();
        bg.color = new Color(0.02f, 0.05f, 0.09f, 0.9f);
        bg.raycastTarget = false;

        var fillRt = Fx.UI(name + "Fill", bgRt);
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.pivot = new Vector2(0f, 0.5f);
        fillRt.offsetMin = new Vector2(2f, 2f);
        fillRt.offsetMax = new Vector2(-2f, -2f);

        var fill = fillRt.gameObject.AddComponent<Image>();
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = 1f;
        fill.raycastTarget = false;
        return fill;
    }

    public void Apply(Vitals v)
    {
        Set(fills[0], v.Oxygen, v.OxygenLevel);
        Set(fills[1], v.Energy, v.EnergyLevel);
        Set(fills[2], v.Sanity, v.SanityLevel);
    }

    static void Set(Image fill, float value, VitalLevel level)
    {
        fill.fillAmount = Mathf.Clamp01(value);
        fill.color = level == VitalLevel.Critical
            ? Fx.Red
            : level == VitalLevel.Warning ? Fx.Amber : Fx.Cyan;
    }
}
