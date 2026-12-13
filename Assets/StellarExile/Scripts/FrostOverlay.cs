using UnityEngine;
using UnityEngine.UI;

// Синеватая дымка по краям экрана при морозе. Чем холоднее, тем заметнее
public class FrostOverlay : MonoBehaviour
{
    Image image;

    public static FrostOverlay Create(RectTransform parent)
    {
        var rt = Fx.UI("FrostOverlay", parent);
        Fx.Stretch(rt);
        rt.SetAsFirstSibling();   // под панелями интерфейса
        var img = rt.gameObject.AddComponent<Image>();
        img.raycastTarget = false;
        var overlay = rt.gameObject.AddComponent<FrostOverlay>();
        overlay.image = img;
        overlay.Set(0f);
        return overlay;
    }

    public void Set(float temp)
    {
        float k = Mathf.Clamp01(-temp / 40f);   // 0 при 0°, полная сила при -40°
        image.color = new Color(0.6f, 0.8f, 1f, k * 0.25f);
    }
}
