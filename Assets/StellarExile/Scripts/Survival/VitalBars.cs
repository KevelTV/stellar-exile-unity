using UnityEngine;
using UnityEngine.UI;

// Компактные индикаторы кислорода и энергии для панели выживания.
public class VitalBars : MonoBehaviour
{
    Image oxygenFill;
    Image energyFill;

    public static VitalBars Create(RectTransform parent)
    {
        var bars = parent.gameObject.AddComponent<VitalBars>();
        bars.oxygenFill = MakeBar(parent, "OxygenBar", -370f);
        bars.energyFill = MakeBar(parent, "EnergyBar", -425f);
        return bars;
    }

    static Image MakeBar(RectTransform parent, string name, float y)
    {
        var bgRt = Fx.UI(name + "Background", parent);
        bgRt.anchorMin = bgRt.anchorMax = new Vector2(0.5f, 1f);
        bgRt.pivot = new Vector2(0.5f, 1f);
        bgRt.anchoredPosition = new Vector2(-355f, y);
        bgRt.sizeDelta = new Vector2(150f, 10f);

        var bg = bgRt.gameObject.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.1f, 0.15f, 0.85f);
        bg.raycastTarget = false;

        var fillRt = Fx.UI(name + "Fill", bgRt);
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.pivot = new Vector2(0f, 0.5f);
        fillRt.offsetMin = new Vector2(1f, 1f);
        fillRt.offsetMax = new Vector2(-1f, -1f);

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
        Set(oxygenFill, v.Oxygen, v.OxygenLevel);
        Set(energyFill, v.Energy, v.EnergyLevel);
    }

    static void Set(Image fill, float value, VitalLevel level)
    {
        fill.fillAmount = Mathf.Clamp01(value);
        fill.color = level == VitalLevel.Critical
            ? Fx.Red
            : level == VitalLevel.Warning ? Fx.Amber : Fx.Cyan;
    }
}
