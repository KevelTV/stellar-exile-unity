using UnityEngine;
using UnityEngine.UI;

// Синеватая дымка по краям экрана при морозе. Появляется с −8° и максимума достигает к −35°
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
        float k = Mathf.InverseLerp(-8f, -35f, temp);
        image.color = new Color(0.6f, 0.8f, 1f, k * 0.22f);
    }
}
