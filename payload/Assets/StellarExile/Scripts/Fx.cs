using UnityEngine;
using UnityEngine.Rendering;

public static class Fx
{
    public static readonly Color Cyan = Hex(0x00E5FF);
    public static readonly Color Teal = Hex(0x00BCD4);
    public static readonly Color Magenta = Hex(0xE040FB);
    public static readonly Color Red = Hex(0xFF5252);
    public static readonly Color Amber = Hex(0xFFD54F);
    public static readonly Color Violet = Hex(0x4A148C);
    public static readonly Color DeepTeal = Hex(0x006064);
    public static readonly Color Panel = Hex(0x0A0F18);
    public static readonly Color WallBlue = Hex(0x1565C0);

    static Shader shader;
    static Texture2D softCircle, vignette;

    public static Color Hex(int rgb, float a = 1f) =>
        new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);

    static Material NewMat(Color c)
    {
        if (shader == null) shader = Resources.Load<Shader>("StellarVertexColor");
        if (shader == null) Debug.LogError("Не найден Resources/StellarVertexColor.shader");
        return new Material(shader) { color = c };
    }

    // Непрозрачный материал; shaded = псевдоосвещение граней
    public static Material Solid(Color c, bool shaded = true)
    {
        var m = NewMat(c);
        m.SetFloat("_Shade", shaded ? 1f : 0f);
        return m;
    }

    // Мягкая тёмная клякса на земле: дешёвая «тень» под зданием, рисуется после земли
    public static Material Blob(float alpha)
    {
        var m = NewMat(new Color(0.02f, 0.03f, 0.09f, alpha));
        m.mainTexture = SoftCircle;
        m.SetFloat("_Shade", 0f);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.renderQueue = 2450;
        return m;
    }

    // Аддитивное свечение; soft = мягкий круг (для частиц и ореолов), иначе ровная заливка (для линий)
    public static Material Glow(Color c, bool soft = true)
    {
        var m = NewMat(c);
        if (soft) m.mainTexture = SoftCircle;
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.One);
        m.SetFloat("_ZWrite", 0f);
        m.renderQueue = 3000;
        return m;
    }

    public static Texture2D SoftCircle =>
        softCircle != null ? softCircle : softCircle = Radial(64, d => Mathf.Pow(Mathf.Clamp01(1f - d), 2f));

    public static Texture2D Vignette =>
        vignette != null ? vignette : vignette = Radial(128, d => Mathf.SmoothStep(0f, 1f, (d - 0.55f) / 0.6f));

    static Texture2D Radial(int size, System.Func<float, float> alphaAt)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[size * size];
        float half = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x - half, y - half).magnitude / half;
                px[y * size + x] = new Color(1f, 1f, 1f, alphaAt(d));
            }
        tex.SetPixels32(px);
        tex.Apply();
        return tex;
    }

    public static Sprite ToSprite(Texture2D t) =>
        Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));

    public static Transform Prim(PrimitiveType type, Transform parent, Material mat, string name)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go.transform;
    }

    public static LineRenderer Ring(Transform parent, Color c, float radius, float width, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.loop = true;
        lr.positionCount = 48;
        lr.widthMultiplier = width;
        lr.sharedMaterial = Glow(c, false);
        SetRadius(lr, radius);
        return lr;
    }

    public static void SetRadius(LineRenderer lr, float r)
    {
        int n = lr.positionCount;
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2f / n;
            lr.SetPosition(i, new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f));
        }
    }

    // --- UI ---
    public static RectTransform UI(string name, Transform parent)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        return rt;
    }

    public static void Stretch(RectTransform rt, float inset = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }
}
