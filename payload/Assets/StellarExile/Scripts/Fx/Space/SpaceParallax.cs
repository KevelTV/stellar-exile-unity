using System;
using System.Collections.Generic;
using UnityEngine;

// Космический фон: звёздный параллакс, туманность, дрейфующие обломки ковчега и пульсирующая планета.
// Всё создаётся один раз, дальше объекты только сдвигаются. Новые объекты не рождаются:
// FxPool выдаёт те же, что уже созданы, и не даёт вырасти за лимит
[DefaultExecutionOrder(100)]
public class SpaceParallax : MonoBehaviour
{
    // Один движущийся элемент фона: звезда или обломок
    struct Mover
    {
        public Transform T;
        public Vector2 Base;    // стартовая точка в координатах фона
        public Vector2 Dir;     // направление дрейфа, единичный вектор
        public float Speed;     // личный множитель скорости
        public float Factor;    // глубина слоя: какую долю сдвига камеры он повторяет
        public float Spin;      // вращение, градусов в секунду
        public float Rot0;      // стартовый угол
    }

    FxConfig cfg;
    Camera cam;
    Vector3 originPos;          // позиция камеры при построении, от неё считается сдвиг
    float halfW, halfH;         // половины экрана в единицах фона
    float time;
    bool alarm;                 // есть критический показатель: планета краснеет
    Color glowTint;
    FxPool<SpriteRenderer> pool;
    Mover[] stars = new Mover[0];
    Mover[] debris = new Mover[0];
    Sprite dotSprite;
    Sprite[] debrisSprites;
    SpriteRenderer nebula, planetDisc, planetGlow;
    Vector2 planetBase;

    const float PlanetFactor = 0.03f;     // планета почти не уходит при сдвиге камеры
    const float BackdropDistance = 60f;   // фон стоит далеко за сценой и смотрит в камеру

    public void Build(Camera camera)
    {
        cam = camera;
        cfg = Resources.Load<FxConfig>("FxConfig");
        if (cfg == null) cfg = ScriptableObject.CreateInstance<FxConfig>();

        originPos = cam.transform.position;
        halfH = cam.orthographicSize;
        halfW = halfH * cam.aspect;
        // Фон повёрнут как камера, поэтому его координаты совпадают с экраном
        transform.SetPositionAndRotation(originPos + cam.transform.forward * BackdropDistance, cam.transform.rotation);

        glowTint = cfg.Cyan;
        pool = new FxPool<SpriteRenderer>(NewRenderer, cfg.MaxBackdropSprites);
        var rnd = new System.Random(42);   // фиксированное зерно: фон одинаковый при каждом запуске

        // Текстуры создаются один раз при старте
        dotSprite = MakeSprite(DotTex());
        nebula = Make("Nebula", MakeSprite(NebulaTex(cfg)), -30);
        nebula.color = new Color(1f, 1f, 1f, cfg.NebulaAlpha);
        nebula.transform.localScale = new Vector3(2f * halfW * 1.5f, 2f * halfH * 1.5f, 1f);

        planetBase = cfg.PlanetPosition;
        planetGlow = Make("PlanetGlow", MakeSprite(GlowTex()), -29);
        planetDisc = Make("Planet", MakeSprite(DiscTex(cfg)), -28);
        planetDisc.transform.localScale = Vector3.one * cfg.PlanetRadius * 2f;

        debrisSprites = MakeDebris(rnd, cfg);
        BuildStars(rnd);
        BuildDebris(rnd);
    }

    // Звёзды трёх слоёв. Порядок отрисовки ниже планеты, кроме самых ближних
    void BuildStars(System.Random rnd)
    {
        int[] counts = { cfg.FarStars, cfg.MidStars, cfg.NearStars };
        float[] factors = { cfg.FarFactor, cfg.MidFactor, cfg.NearFactor };
        float[] sizes = { cfg.FarStarSize, cfg.MidStarSize, cfg.NearStarSize };
        Color[] colors = { Color.Lerp(Color.white, cfg.ElectricBlue, 0.3f), Color.white, cfg.Cyan };
        int[] orders = { -26, -25, -24 };

        var list = new List<Mover>();
        for (int layer = 0; layer < 3; layer++)
        {
            for (int i = 0; i < counts[layer]; i++)
            {
                SpriteRenderer r = pool.Get();
                if (r == null) break;   // лимит исчерпан: звёзд меньше, но всё работает
                r.sprite = dotSprite;
                r.sortingOrder = orders[layer];
                Color c = colors[layer];
                r.color = new Color(c.r, c.g, c.b, cfg.StarAlpha * Rand(rnd, 0.5f, 1f));
                r.transform.localScale = Vector3.one * sizes[layer] * Rand(rnd, 0.7f, 1.3f);
                list.Add(NewMover(r.transform, rnd, factors[layer], 0.5f, 1f));
            }
        }
        stars = list.ToArray();
    }

    // Обломки ковчега летят в основном по горизонтали и медленно вращаются
    void BuildDebris(System.Random rnd)
    {
        var list = new List<Mover>();
        for (int i = 0; i < cfg.Debris; i++)
        {
            SpriteRenderer r = pool.Get();
            if (r == null) break;
            r.sprite = debrisSprites[i % debrisSprites.Length];
            r.sortingOrder = -23;
            r.color = new Color(1f, 1f, 1f, 0.9f);
            r.transform.localScale = Vector3.one * Rand(rnd, cfg.DebrisMinSize, cfg.DebrisMaxSize);

            var m = NewMover(r.transform, rnd, cfg.DebrisFactor, 0.6f, 1f);
            m.Dir = new Vector2(rnd.Next(2) == 0 ? -1f : 1f, Rand(rnd, -0.2f, 0.2f)).normalized;
            m.Spin = Rand(rnd, -cfg.DebrisSpin, cfg.DebrisSpin);
            m.Rot0 = Rand(rnd, 0f, 360f);
            list.Add(m);
        }
        debris = list.ToArray();
    }

    Mover NewMover(Transform t, System.Random rnd, float factor, float speedMin, float speedMax)
    {
        float a = Rand(rnd, 0f, Mathf.PI * 2f);
        return new Mover
        {
            T = t,
            Base = new Vector2(Rand(rnd, -halfW, halfW), Rand(rnd, -halfH, halfH)),
            Dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a)),
            Speed = Rand(rnd, speedMin, speedMax),
            Factor = factor
        };
    }

    // Выполняется после MapCamera: фон едет вместе с камерой и не отстаёт на кадр
    void LateUpdate()
    {
        if (cam == null) return;
        time += Time.deltaTime;
        transform.position = cam.transform.position + cam.transform.forward * BackdropDistance;
        Vector2 off = CameraOffset();

        MoveSet(stars, off, cfg.StarDrift, 0.5f);
        MoveSet(debris, off, cfg.DebrisSpeed, 1.5f);

        Vector2 n = -off * cfg.NebulaFactor;
        nebula.transform.localPosition = new Vector3(n.x, n.y, 0f);

        TickPlanet(off);
    }

    // Сдвиг камеры относительно точки построения, в координатах фона
    Vector2 CameraOffset()
    {
        Vector3 d = cam.transform.position - originPos;
        return new Vector2(Vector3.Dot(d, cam.transform.right), Vector3.Dot(d, cam.transform.up));
    }

    // Двигает набор: дрейф плюс параллакс. Ушедшее за край появляется с другой стороны
    void MoveSet(Mover[] set, Vector2 off, float speed, float margin)
    {
        float wx = halfW + margin, wy = halfH + margin;
        for (int i = 0; i < set.Length; i++)
        {
            Mover s = set[i];
            float x = Wrap(s.Base.x + s.Dir.x * speed * s.Speed * time - off.x * s.Factor, wx);
            float y = Wrap(s.Base.y + s.Dir.y * speed * s.Speed * time - off.y * s.Factor, wy);
            s.T.localPosition = new Vector3(x, y, 0f);
            s.T.localRotation = Quaternion.Euler(0f, 0f, s.Rot0 + s.Spin * time);
        }
    }

    void TickPlanet(Vector2 off)
    {
        Vector2 p = planetBase - off * PlanetFactor;
        planetDisc.transform.localPosition = new Vector3(p.x, p.y, 0f);
        planetGlow.transform.localPosition = new Vector3(p.x, p.y, 0f);

        // Дыхание: свечение чуть увеличивается и уменьшается
        float pulse = Mathf.Sin(time * cfg.PulseSpeed);
        float d = cfg.PlanetRadius * 2f * 1.8f * (1f + cfg.PulseAmount * pulse);
        planetGlow.transform.localScale = Vector3.one * d;

        // Тревога: цвет плавно уходит в оранжевый и возвращается обратно
        Color target = alarm ? cfg.AlarmOrange : cfg.Cyan;
        glowTint = Color.Lerp(glowTint, target, Time.deltaTime * 2f);
        planetGlow.color = new Color(glowTint.r, glowTint.g, glowTint.b, cfg.GlowAlpha * (0.85f + 0.15f * pulse));
    }

    // Вызывается при каждом обновлении состояния: фон сам реагирует на опасность
    public void Apply(Vitals v)
    {
        alarm = v.OxygenLevel == VitalLevel.Critical || v.EnergyLevel == VitalLevel.Critical;
    }

    // Возвращает v в диапазоне [-m, m], переход через край даёт перенос на другую сторону
    static float Wrap(float v, float m)
    {
        float span = m * 2f;
        float r = (v + m) % span;
        if (r < 0f) r += span;
        return r - m;
    }

    static float Rand(System.Random rnd, float min, float max) => Mathf.Lerp(min, max, (float)rnd.NextDouble());

    SpriteRenderer NewRenderer()
    {
        var go = new GameObject("Element");
        go.transform.SetParent(transform, false);
        return go.AddComponent<SpriteRenderer>();
    }

    SpriteRenderer Make(string name, Sprite sprite, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var r = go.AddComponent<SpriteRenderer>();
        r.sprite = sprite;
        r.sortingOrder = order;
        return r;
    }

    // ----- Текстуры: строятся один раз при старте -----

    static Sprite MakeSprite(Texture2D tex) =>
        Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);

    // Рисует текстуру по формуле. x и y идут от -1 до 1
    static Texture2D Paint(int w, int h, Func<float, float, Color> pixel)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = pixel((x + 0.5f) / w * 2f - 1f, (y + 0.5f) / h * 2f - 1f);
        tex.SetPixels(px);
        tex.Apply(false, true);
        return tex;
    }

    // Мягкая точка для звёзд
    static Texture2D DotTex() => Paint(16, 16, (x, y) =>
    {
        float r = Mathf.Sqrt(x * x + y * y);
        return new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0.5f, 1f, r));
    });

    // Мягкое свечение вокруг планеты
    static Texture2D GlowTex() => Paint(128, 128, (x, y) =>
    {
        float r = Mathf.Sqrt(x * x + y * y);
        float a = Mathf.Clamp01(1f - r);
        return new Color(1f, 1f, 1f, a * a);
    });

    // Диск планеты: освещение слева сверху, полосы и светящийся край
    static Texture2D DiscTex(FxConfig c) => Paint(256, 256, (x, y) =>
    {
        float r2 = x * x + y * y;
        if (r2 >= 1f) return Color.clear;
        float z = Mathf.Sqrt(1f - r2);
        float light = Mathf.Max(0f, Vector3.Dot(new Vector3(x, y, z), Vector3.Normalize(new Vector3(-0.5f, 0.6f, 0.6f))));
        float bands = Mathf.PerlinNoise(x * 2.5f + 3f, y * 6f + 1f);
        Color body = Color.Lerp(c.ElectricBlue * 0.25f, c.Cyan, light * 0.8f + bands * 0.2f);
        float rim = Mathf.Pow(1f - z, 2.5f);
        Color col = body + c.Cyan * (rim * 0.6f);
        col.a = Mathf.Clamp01((1f - Mathf.Sqrt(r2)) * 64f);   // сглаженный край
        return col;
    });

    // Туманность: шум в несколько октав, мягкие края
    static Texture2D NebulaTex(FxConfig c) => Paint(256, 256, (x, y) =>
    {
        float n = 0f, amp = 0.5f, f = 1.5f;
        for (int o = 0; o < 4; o++)
        {
            n += amp * Mathf.PerlinNoise(x * f + 10f, y * f + 20f);
            f *= 2f;
            amp *= 0.5f;
        }
        float r = Mathf.Sqrt(x * x + y * y);
        float a = Mathf.Clamp01((n - 0.25f) * 1.6f) * Mathf.Clamp01(1f - r);
        Color col = Color.Lerp(c.ElectricBlue, c.Cyan, n);
        col.a = a;
        return col;
    });

    // Три варианта обломков: случайный многоугольник с полосами обшивки
    static Sprite[] MakeDebris(System.Random rnd, FxConfig c)
    {
        var sprites = new Sprite[3];
        for (int k = 0; k < sprites.Length; k++)
        {
            int n = 6 + rnd.Next(3);
            var verts = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float a = (i + Rand(rnd, 0f, 0.5f)) / n * Mathf.PI * 2f;
                float r = Rand(rnd, 0.5f, 0.85f);
                verts[i] = new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
            }
            sprites[k] = MakeSprite(Paint(64, 64, (x, y) =>
            {
                if (!Inside(x, y, verts)) return Color.clear;
                float shade = 0.55f + 0.45f * (y + 1f) * 0.5f;          // верх светлее
                float stripe = Mathf.Abs(Mathf.Sin((x + y) * 18f)) * 0.08f; // полосы обшивки
                Color col = c.Metal * (shade + stripe);
                col.a = 1f;
                return col;
            }));
        }
        return sprites;
    }

    // Точка внутри многоугольника (алгоритм луча)
    static bool Inside(float x, float y, Vector2[] poly)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            Vector2 a = poly[i], b = poly[j];
            if ((a.y > y) != (b.y > y) && x < (b.x - a.x) * (y - a.y) / (b.y - a.y) + a.x)
                inside = !inside;
        }
        return inside;
    }
}
