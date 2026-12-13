using UnityEngine;
using UnityEngine.UI;

// UI-эффект низкого рассудка. Читает только нормализованный снимок Vitals.
public class SanityFx : MonoBehaviour
{
    Image noiseImage;
    Image redEdge;
    Image blueEdge;
    Image glitchBar;
    RectTransform glitchRect;

    float intensity;
    float glitchTimer;

    public static SanityFx Create(RectTransform parent)
    {
        var root = Fx.UI("SanityFx", parent);
        Fx.Stretch(root);
        root.SetAsFirstSibling();

        var fx = root.gameObject.AddComponent<SanityFx>();
        fx.Build(root);
        return fx;
    }

    void Build(RectTransform root)
    {
        // Тонкая цветная кайма по сторонам — намёк на аберрацию без отдельного шейдера.
        redEdge = MakeImage(root, "SanityRedEdge", new Color(1f, 0.08f, 0.12f, 0f));
        redEdge.rectTransform.anchorMin = Vector2.zero;
        redEdge.rectTransform.anchorMax = new Vector2(0.08f, 1f);
        redEdge.rectTransform.offsetMin = Vector2.zero;
        redEdge.rectTransform.offsetMax = Vector2.zero;

        blueEdge = MakeImage(root, "SanityBlueEdge", new Color(0.05f, 0.65f, 1f, 0f));
        blueEdge.rectTransform.anchorMin = new Vector2(0.92f, 0f);
        blueEdge.rectTransform.anchorMax = Vector2.one;
        blueEdge.rectTransform.offsetMin = Vector2.zero;
        blueEdge.rectTransform.offsetMax = Vector2.zero;

        // Полупрозрачный процедурный шум поверх экрана.
        noiseImage = MakeImage(root, "SanityNoise", new Color(1f, 1f, 1f, 0f));
        Fx.Stretch(noiseImage.rectTransform);
        noiseImage.sprite = MakeNoiseSprite();
        noiseImage.type = Image.Type.Simple;

        // Горизонтальная полоса кратковременного глитча.
        glitchBar = MakeImage(root, "SanityGlitch", new Color(0.2f, 0.9f, 1f, 0f));
        glitchRect = glitchBar.rectTransform;
        glitchRect.anchorMin = new Vector2(0f, 0.4f);
        glitchRect.anchorMax = new Vector2(1f, 0.42f);
        glitchRect.offsetMin = Vector2.zero;
        glitchRect.offsetMax = Vector2.zero;
    }

    static Image MakeImage(Transform parent, string name, Color color)
    {
        var rt = Fx.UI(name, parent);
        var image = rt.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    // Вызывается вместе с остальными эффектами из GameBootstrap.Refresh().
    public void Apply(Vitals v)
    {
        intensity = v.SanityLevel == VitalLevel.Ok
            ? 0f
            : Mathf.InverseLerp(0.65f, 0f, v.Sanity);

        if (v.SanityLevel == VitalLevel.Warning)
            intensity = Mathf.Max(intensity, 0.12f);
        else if (v.SanityLevel == VitalLevel.Critical)
            intensity = Mathf.Max(intensity, 0.35f);
    }

    void Update()
    {
        float pulse = 0.75f + 0.25f * Mathf.Sin(Time.unscaledTime * 2.1f);
        float alpha = intensity * pulse;

        redEdge.color = new Color(1f, 0.08f, 0.12f, alpha * 0.16f);
        blueEdge.color = new Color(0.05f, 0.65f, 1f, alpha * 0.12f);
        noiseImage.color = new Color(1f, 1f, 1f, alpha * 0.09f);

        if (intensity <= 0f)
        {
            glitchBar.color = new Color(0.2f, 0.9f, 1f, 0f);
            return;
        }

        glitchTimer -= Time.unscaledDeltaTime;
        if (glitchTimer <= 0f)
        {
            // Чем ниже рассудок, тем чаще короткий визуальный сбой.
            glitchTimer = Random.Range(0.25f, 2.2f) / Mathf.Lerp(0.5f, 2f, intensity);
            float y = Random.Range(0.15f, 0.85f);
            glitchRect.anchorMin = new Vector2(0f, y);
            glitchRect.anchorMax = new Vector2(1f, y + Random.Range(0.006f, 0.025f));
            glitchRect.anchoredPosition = new Vector2(Random.Range(-8f, 8f), 0f);
            glitchBar.color = new Color(0.2f, 0.9f, 1f, alpha * Random.Range(0.08f, 0.25f));
        }
        else
        {
            glitchBar.color = Color.Lerp(
                glitchBar.color,
                new Color(0.2f, 0.9f, 1f, 0f),
                Time.unscaledDeltaTime * 8f);
        }
    }

    static Sprite MakeNoiseSprite()
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "SanityNoiseTexture";
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Point;

        var pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            byte value = (byte)Random.Range(80, 256);
            pixels[i] = new Color32(value, value, value, 255);
        }

        texture.SetPixels32(pixels);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f));
    }
}
