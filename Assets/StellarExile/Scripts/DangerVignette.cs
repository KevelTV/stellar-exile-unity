using UnityEngine;
using UnityEngine.UI;

public class DangerVignette : MonoBehaviour
{
    public bool Active;
    public Color Tint = new Color(1f, 0.32f, 0.32f); // для холода подставь голубой

    Image image;
    float strength;

    public static DangerVignette Create(Transform parent)
    {
        var rt = Fx.UI("DangerVignette", parent);
        Fx.Stretch(rt);
        var v = rt.gameObject.AddComponent<DangerVignette>();
        v.image = rt.gameObject.AddComponent<Image>();
        v.image.sprite = Fx.ToSprite(Fx.Vignette);
        v.image.raycastTarget = false; // не перехватывает касания
        v.image.color = Color.clear;
        return v;
    }

    void Update()
    {
        strength = Mathf.MoveTowards(strength, Active ? 1f : 0f, Time.deltaTime / 0.6f);
        float pulse = Mathf.Lerp(0.3f, 0.65f, Mathf.PingPong(Time.time / 0.9f, 1f));
        image.color = new Color(Tint.r, Tint.g, Tint.b, pulse * strength);
    }
}
