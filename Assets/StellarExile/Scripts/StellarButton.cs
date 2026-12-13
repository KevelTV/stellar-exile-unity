using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StellarButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    public event Action Clicked;
    public bool Interactable = true;
    public bool Pulse;
    public Color Tint = Fx.Cyan;
    public Text Label;

    Image border, fill;
    bool pressed;

    public static StellarButton Create(Transform parent, Font font, string text)
    {
        var rt = Fx.UI("StellarButton", parent);
        var b = rt.gameObject.AddComponent<StellarButton>();
        b.border = rt.gameObject.AddComponent<Image>();

        var fillRt = Fx.UI("Fill", rt);
        Fx.Stretch(fillRt, 3f);
        b.fill = fillRt.gameObject.AddComponent<Image>();
        b.fill.raycastTarget = false;

        var labelRt = Fx.UI("Label", rt);
        Fx.Stretch(labelRt);
        b.Label = labelRt.gameObject.AddComponent<Text>();
        b.Label.font = font;
        b.Label.fontSize = 34;
        b.Label.fontStyle = FontStyle.Bold;
        b.Label.alignment = TextAnchor.MiddleCenter;
        b.Label.raycastTarget = false;
        b.Label.text = text;
        return b;
    }

    void Update()
    {
        bool down = pressed && Interactable;
        float target = down ? 0.94f : 1f;
        if (Pulse && Interactable && !down) target = 1f + 0.03f * Mathf.Sin(Time.unscaledTime * 4f);
        float s = Mathf.Lerp(transform.localScale.x, target, Time.unscaledDeltaTime * 20f);
        transform.localScale = Vector3.one * s;

        Color tint = Interactable ? Tint : Fx.Hex(0x546E7A);
        border.color = tint;
        fill.color = Color.Lerp(Fx.Panel, tint, down ? 0.35f : 0.15f);
        Label.color = tint;
    }

    public void OnPointerDown(PointerEventData e) => pressed = true;
    public void OnPointerUp(PointerEventData e) => pressed = false;

    public void OnPointerClick(PointerEventData e)
    {
        if (Interactable) Clicked?.Invoke();
    }
}
