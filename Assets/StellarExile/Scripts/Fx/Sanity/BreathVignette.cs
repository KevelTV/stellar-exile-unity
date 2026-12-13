using UnityEngine;
using UnityEngine.UI;

// Дыхание экрана при нехватке воздуха: по краям краснеет и медленно «дышит».
// При критическом уровне вдох длиннее и краснота сильнее
public class BreathVignette : MonoBehaviour
{
    const float WarnPeriod = 3.5f;   // секунд на один вдох при предупреждении
    const float CritPeriod = 5f;     // при критическом — медленнее и тяжелее
    const float WarnAlpha = 0.12f;
    const float CritAlpha = 0.4f;

    Image image;
    float phase, alpha, targetAlpha, period = WarnPeriod;
    Color tint = Fx.Red;

    public static BreathVignette Create(RectTransform parent)
    {
        var rt = Fx.UI("BreathVignette", parent);
        Fx.Stretch(rt);
        rt.SetAsFirstSibling();   // под панелями интерфейса
        var img = rt.gameObject.AddComponent<Image>();
        img.raycastTarget = false;
        img.sprite = VignetteSprite();
        img.color = Color.clear;
        var v = rt.gameObject.AddComponent<BreathVignette>();
        v.image = img;
        return v;
    }

    // Вызывается раз в секунду из GameBootstrap
    public void Apply(Vitals v)
    {
        if (v.OxygenLevel == VitalLevel.Ok)
        {
            targetAlpha = 0f;
            return;
        }
        bool crit = v.OxygenLevel == VitalLevel.Critical;
        targetAlpha = crit ? CritAlpha : WarnAlpha;
        tint = crit ? Fx.Red : Fx.Amber;
        period = crit ? CritPeriod : WarnPeriod;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        phase = Mathf.Repeat(phase + dt * 2f * Mathf.PI / period, 2f * Mathf.PI);
        alpha = Mathf.MoveTowards(alpha, targetAlpha, dt * 0.5f);

        // Вдох и выдох: плавная синусоида от 0 до 1
        float breath = 0.5f + 0.5f * Mathf.Sin(phase);
        Color c = tint;
        c.a = alpha * breath;
        image.color = c;
    }

    // Радиальная маска: в центре прозрачно, по краям плотно. Строится один раз
    static Sprite VignetteSprite()
    {
        const int n = 128;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f;
                float dy = (y + 0.5f) / n * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                px[y * n + x] = new Color(1f, 1f, 1f, Mathf.SmoothStep(0.45f, 1f, r));
            }
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
    }
}
