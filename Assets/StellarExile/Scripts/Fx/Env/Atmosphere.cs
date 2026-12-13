using System.Collections.Generic;
using UnityEngine;

// Пар и утечки. Вентиляция всегда немного выпускает пар.
// Пробоина выбрасывает воздух, и чем хуже воздух, тем сильнее утечка
public class Atmosphere : MonoBehaviour
{
    const int Cap = 60;                // максимум одновременных клубов
    const float VentPerSec = 0.3f;     // фоновый пар
    const float LeakWarnPerSec = 1f;   // утечка при предупреждении
    const float LeakCritPerSec = 2.5f; // и при критическом уровне

    static readonly Color VentColor = new Color(1f, 1f, 1f, 0.35f);
    static readonly Color LeakColor = new Color(0.4f, 0.95f, 1f, 0.5f);

    // Один клуб пара: сам несёт свою скорость, возраст и цвет
    public class Puff : MonoBehaviour
    {
        public SpriteRenderer R;
        public Vector3 Vel;
        public float Age, Life, Size;
        public Color Tint;
    }

    FxPool<Puff> pool;
    readonly List<Puff> live = new List<Puff>(Cap);
    Vector3[] spots;
    Camera cam;
    Sprite dot;
    float ventAcc, leakAcc, leakRate;

    public static Atmosphere Create(Camera camera, Vector3[] spots)
    {
        var a = new GameObject("Atmosphere").AddComponent<Atmosphere>();
        a.cam = camera;
        a.spots = spots;
        a.dot = DotSprite();
        a.pool = new FxPool<Puff>(() => a.NewPuff(), Cap);
        return a;
    }

    Puff NewPuff()
    {
        var go = new GameObject("Puff");
        go.transform.SetParent(transform, false);
        var p = go.AddComponent<Puff>();
        p.R = go.AddComponent<SpriteRenderer>();
        p.R.sprite = dot;
        return p;
    }

    // Вызывается раз в секунду из GameBootstrap
    public void Apply(Vitals v)
    {
        leakRate = v.OxygenLevel == VitalLevel.Critical ? LeakCritPerSec
                 : v.OxygenLevel == VitalLevel.Warning ? LeakWarnPerSec
                 : 0f;
    }

    void Update()
    {
        if (cam == null || spots == null || spots.Length == 0) return;
        float dt = Time.deltaTime;

        // Новые клубы: фоновый пар и утечки
        ventAcc += VentPerSec * dt;
        while (ventAcc >= 1f) { ventAcc -= 1f; Spawn(VentColor, 2.5f, 0.35f, 0.35f); }
        leakAcc += leakRate * dt;
        while (leakAcc >= 1f) { leakAcc -= 1f; Spawn(LeakColor, 1.2f, 1.2f, 0.22f); }

        // Живые клубы: разрастаются, гаснут и возвращаются в пул
        for (int i = live.Count - 1; i >= 0; i--)
        {
            Puff p = live[i];
            p.Age += dt;
            if (p.Age >= p.Life)
            {
                live.RemoveAt(i);
                pool.Release(p);
                continue;
            }

            float k = p.Age / p.Life;          // 0 в начале, 1 в конце
            p.Vel *= 1f - 0.6f * dt;           // сопротивление воздуха гасит скорость
            p.transform.position += p.Vel * dt;
            p.transform.localScale = Vector3.one * (p.Size * (0.6f + 0.9f * k));

            Color c = p.Tint;
            c.a = p.Tint.a * (1f - k);
            p.R.color = c;
        }
    }

    void Spawn(Color tint, float life, float speed, float size)
    {
        Puff p = pool.Get();
        if (p == null) return;   // лимит: лишний клуб просто не рисуется

        Vector3 src = spots[Random.Range(0, spots.Length)];
        p.transform.position = src + Vector3.up * 0.6f + Random.insideUnitSphere * 0.25f;
        p.transform.rotation = cam.transform.rotation;   // спрайт смотрит в камеру
        p.Vel = Vector3.up * speed + Random.insideUnitSphere * speed * 0.3f;
        p.Age = 0f;
        p.Life = life;
        p.Size = size;
        p.Tint = tint;
        p.gameObject.SetActive(true);
        live.Add(p);
    }

    // Мягкая точка для клубов: создаётся один раз
    static Sprite DotSprite()
    {
        const int n = 16;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / (n / 2f) - 1f;
                float dy = (y + 0.5f) / (n / 2f) - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                px[y * n + x] = new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0.4f, 1f, r));
            }
        tex.SetPixels(px);
        tex.Apply(false, true);
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
    }
}
