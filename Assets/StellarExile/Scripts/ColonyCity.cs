using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Колония на большой карте: реактор в центре, 9 зданий разбросаны по острову и соединены дорогами.
// Состояния здания: площадка (уровень 0), готово (растёт с уровнем), стройка (леса, искры,
// полоска прогресса). Над зданием, которое можно улучшить, висит кристалл.
// По дорогам ходят рабочие: чем больше жителей, тем их больше (до MaxWorkers).
// Здания собраны из примитивов: позже каждое можно заменить своей моделью, не трогая слоты
public class ColonyCity : MonoBehaviour
{
    // --- Карта: меняй координаты, чтобы переставить здания (x, z). Индекс = номер здания в GameRules ---
    public const float MapRadius = 9.6f;
    const float ModelScale = 1.7f;    // размер зданий: крупно, чтобы читались на телефоне

    static readonly Vector2[] Layout =
    {
        new Vector2(0f, 0f),        // 0 реактор
        new Vector2(-5.4f, 0.6f),   // 1 свалка
        new Vector2(2.4f, -3.6f),   // 2 топливный завод
        new Vector2(5.4f, -1.2f),   // 3 казарма
        new Vector2(-4.4f, 3.6f),   // 4 лагерь подготовки
        new Vector2(-5.2f, -4.6f),  // 5 лаборатория
        new Vector2(-0.6f, 4.6f),   // 6 лазарет
        new Vector2(-2.6f, -2.2f),  // 7 печь
        new Vector2(3.0f, 2.6f),    // 8 жилой блок
        new Vector2(7.0f, 3.4f),    // 9 сигнальный маяк
    };

    // Рабочие
    const int MaxWorkers = 6;
    const float WorkerSpeed = 1.1f;     // единиц карты в секунду

    // Рост здания по уровням
    const float MinGrow = 0.85f;        // размер здания 1 уровня относительно базового
    const float MaxGrow = 1.3f;         // размер здания максимального уровня (растёт равномерно)
    const float GrowSmooth = 4f;

    public static Vector3 Pos(int index) => new Vector3(Layout[index].x, 0f, Layout[index].y);

    // Событие: игрок тапнул по зданию. Параметр: индекс здания из GameRules
    public event Action<int> BuildingTapped;

    // Энергия колонии 0..1: окна тускнеют, когда энергии нет
    public float Power { get; set; } = 1f;

    // Одно здание: корень, модель и все служебные объекты состояний
    class Slot : MonoBehaviour, IPointerClickHandler
    {
        public int Index;
        public Action<int> Clicked;
        public Transform Model;         // тело здания, растёт по высоте с уровнем
        public Transform Top;           // точка над крышей: сюда крепим всё, что не должно растягиваться
        public Transform Arrow;         // кристалл «можно улучшить»
        public Transform Sparks;        // искры сварки на стройке
        public Transform Glow;          // свечение здания (реактор, лампа, огонь)
        public Transform Blob;          // тень-клякса на земле
        public Transform BarBg, BarFill;
        public Transform[] Poles = new Transform[4];
        public Transform CrownA, CrownB;
        public Material SparkMat, GlowMat;
        public Color GlowColor;
        public Vector3 GlowOffset;
        public float GlowSize = 1.2f;
        public float Height = 1f;       // высота модели при масштабе 1
        public float Grow = MinGrow;    // сглаженный масштаб по высоте
        public float Appear;            // 0..1: плавное появление модели
        public float Phase;             // сдвиг пульсации, чтобы здания дышали не в такт
        public bool CanUpgrade;

        public void OnPointerClick(PointerEventData e)
        {
            // Если касание было перетаскиванием карты, здание не открываем
            if (MapCamera.SuppressTap) return;
            Clicked?.Invoke(Index);
        }
    }

    // Рабочий на дороге: ходит от реактора к зданию и обратно, потом выбирает другое
    class Worker
    {
        public Transform T;
        public int Target;
        public float K, Dir, Side, Speed;
        public bool Active;
    }

    GameState state;
    Quaternion camRot;
    Vector3 camRight;
    readonly Slot[] slots = new Slot[GameRules.BuildingCount];   // индекс 0 (реактор) пустой
    readonly Worker[] workers = new Worker[MaxWorkers];
    int workerTarget;
    Transform drone;

    // Материалы служебных деталей: кристалл улучшения, леса, площадки и тени
    Material glass, warn, padMat, blobMat, markerMat;

    // Свечение на макушке здания: цвет, смещение от крыши и размер. Индекс = номер здания в GameRules
    struct GlowSpec
    {
        public Color Color;
        public Vector3 Offset;
        public float Size;
        public GlowSpec(Color c, Vector3 o, float s) { Color = c; Offset = o; Size = s; }
    }

    // Имя модели, иней на крыше (у печи и костра меньше: они тёплые) и свечение
    static readonly string[] ModelNames = { "reactor_base", "scrapyard", "refinery", "barracks", "camp", "lab", "infirmary", "furnace", "housing", "beacon" };
    static readonly float[] ModelFrost = { 0.5f, 0.6f, 0.6f, 0.6f, 0.45f, 0.6f, 0.6f, 0.15f, 0.6f, 0.6f };
    static readonly GlowSpec[] Glows =
    {
        new GlowSpec(Color.clear, Vector3.zero, 0f),
        new GlowSpec(new Color(1f, 0.84f, 0.31f), new Vector3(0.42f, -0.03f, -0.32f), 0.8f),    // лампа на кране
        new GlowSpec(new Color(1f, 0.48f, 0.1f), new Vector3(-0.5f, -0.1f, 0.36f), 0.9f),       // факел
        new GlowSpec(new Color(1f, 0.84f, 0.31f), new Vector3(-0.5f, -0.22f, -0.17f), 0.6f),    // прожектор вышки
        new GlowSpec(new Color(1f, 0.43f, 0.1f), new Vector3(0.03f, -0.4f, -0.3f), 0.9f),       // костёр
        new GlowSpec(new Color(0.2f, 0.9f, 1f), new Vector3(0f, -0.24f, 0f), 1.3f),             // купол
        new GlowSpec(new Color(0.2f, 0.9f, 1f), new Vector3(-0.36f, -0.01f, -0.28f), 0.7f),     // вытяжка
        new GlowSpec(new Color(1f, 0.43f, 0.1f), new Vector3(0.26f, -0.02f, -0.18f), 1.1f),     // огненный обод трубы
        new GlowSpec(new Color(1f, 0.3f, 0.3f), new Vector3(-0.1f, -0.02f, -0.1f), 0.6f),       // сигнал на крыше
        new GlowSpec(new Color(0.2f, 0.9f, 1f), new Vector3(0f, -0.17f, 0f), 2.2f),             // лампа маяка
    };

    public void Build(Camera camera)
    {
        camRot = camera.transform.rotation;
        camRight = camRot * Vector3.right;

        glass = Fx.Solid(Fx.Cyan, false);
        warn = Fx.Solid(Fx.Hex(0xFFB02E));
        padMat = Fx.Solid(Fx.Hex(0x5E7AA3));
        blobMat = Fx.Blob(0.42f);
        markerMat = Fx.Solid(Fx.Cyan, false);

        // Земля, дороги и декор строятся один раз
        var sites = new Vector3[GameRules.BuildingCount];
        for (int i = 0; i < sites.Length; i++) sites[i] = Pos(i);
        ColonyGround.Build(transform, sites, MapRadius);

        // Основание реактора: ступенчатый барабан с неоновыми кольцами и колонной под светящимся ядром
        var baseMesh = ModelLib.Get(ModelNames[0]);
        if (baseMesh != null) AttachMesh(transform, baseMesh, ModelFrost[0], "ReactorBase");
        var rb = Fx.Prim(PrimitiveType.Quad, transform, blobMat, "ReactorBlob");
        rb.localPosition = new Vector3(0.25f, 0.12f, -0.45f);
        rb.localRotation = Quaternion.Euler(90f, 0f, 0f);
        rb.localScale = new Vector3(4.2f, 3.8f, 1f);

        // Здания
        for (int i = 1; i < GameRules.BuildingCount; i++) slots[i] = MakeSlot(i);
        for (int i = 0; i < workers.Length; i++) workers[i] = MakeWorker(i);

        drone = Fx.Prim(PrimitiveType.Sphere, transform, Fx.Solid(Fx.Red, false), "Drone");
        drone.localScale = Vector3.one * 0.2f;
        var droneGlow = Fx.Prim(PrimitiveType.Quad, drone, Fx.Glow(new Color(Fx.Red.r, Fx.Red.g, Fx.Red.b, 0.6f)), "Glow");
        droneGlow.rotation = camRot;
        droneGlow.localScale = Vector3.one * 5f;
    }

    // Вызывается из GameBootstrap после каждого изменения состояния и раз в секунду
    public void SetState(GameState s)
    {
        state = s;
        for (int i = 1; i < slots.Length; i++)
            slots[i].CanUpgrade = GameRules.BlockReason(s, i) == null;
        workerTarget = Mathf.Clamp(Mathf.CeilToInt(s.residents / 3f), 0, MaxWorkers);
    }

    // Точка над зданием для вспышки завершения стройки и наведения камеры
    public Vector3 PositionOf(int index)
    {
        if (index < 1 || index >= slots.Length) return transform.position + Vector3.up;
        var s = slots[index];
        return s.transform.position + Vector3.up * (s.Height * s.Grow * ModelScale * 0.5f);
    }

    void OnSlotClicked(int index) => BuildingTapped?.Invoke(index);

    // ---------------------------------------------------------------- слоты

    Slot MakeSlot(int index)
    {
        var go = new GameObject("Slot_" + GameRules.Names[index]);
        go.transform.SetParent(transform, false);
        Vector3 pos = Pos(index);
        go.transform.localPosition = pos;
        // Камера смотрит под 45°: видны две стороны здания. Фасад (+Z модели) оборачиваем к зрителю справа
        go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        go.transform.localScale = Vector3.one * ModelScale;

        var s = go.AddComponent<Slot>();
        s.Index = index;
        s.Clicked = OnSlotClicked;
        s.Phase = index * 1.7f;

        // Площадка с мигающими угловыми маркерами. Видна всегда: на ней стоит здание или она ждёт стройки
        Box(go.transform, padMat, new Vector3(0f, 0.06f, 0f), new Vector3(1.3f, 0.05f, 1.3f));
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
                Box(go.transform, markerMat, new Vector3(sx * 0.6f, 0.1f, sz * 0.6f), new Vector3(0.14f, 0.04f, 0.14f));

        // Тень-клякса лежит на земле (не поворачивается вместе со зданием)
        s.Blob = Fx.Prim(PrimitiveType.Quad, transform, blobMat, "Blob");
        s.Blob.localRotation = Quaternion.Euler(90f, 0f, 0f);
        s.Blob.gameObject.SetActive(false);

        s.Model = new GameObject("Model").transform;
        s.Model.SetParent(go.transform, false);
        s.Top = new GameObject("Top").transform;
        s.Top.SetParent(go.transform, false);

        s.Height = AttachModel(s, index);
        s.GlowColor = Glows[index].Color;
        s.GlowOffset = Glows[index].Offset;
        s.GlowSize = Glows[index].Size;

        // Свечение здания на «макушке»
        s.GlowMat = Fx.Glow(new Color(s.GlowColor.r, s.GlowColor.g, s.GlowColor.b, 0.55f));
        s.Glow = Fx.Prim(PrimitiveType.Quad, s.Top, s.GlowMat, "Glow");
        s.Glow.rotation = camRot;
        s.Glow.localPosition = s.GlowOffset;
        s.Glow.localScale = Vector3.one * s.GlowSize;

        // Леса: четыре стойки по углам
        for (int i = 0; i < 4; i++)
        {
            s.Poles[i] = Box(go.transform, warn, Vector3.zero, new Vector3(0.05f, 1f, 0.05f), "Pole");
            s.Poles[i].gameObject.SetActive(false);
        }
        // Искры сварки
        s.SparkMat = Fx.Glow(new Color(1f, 0.6f, 0.1f, 0.8f));
        s.Sparks = Fx.Prim(PrimitiveType.Quad, s.Top, s.SparkMat, "Sparks");
        s.Sparks.rotation = camRot;
        s.Sparks.localPosition = new Vector3(0f, 0.1f, 0f);
        s.Sparks.gameObject.SetActive(false);

        // Полоска прогресса над зданием: фон и заливка смотрят в камеру
        s.BarBg = Box(s.Top, Fx.Solid(Fx.Hex(0x0A0F18), false), new Vector3(0f, 0.7f, 0f), new Vector3(0.9f, 0.1f, 0.03f), "BarBg");
        s.BarBg.rotation = camRot;
        s.BarFill = Box(s.Top, markerMat, new Vector3(0f, 0.7f, 0f), new Vector3(0.86f, 0.06f, 0.04f), "BarFill");
        s.BarFill.rotation = camRot;
        s.BarBg.gameObject.SetActive(false);
        s.BarFill.gameObject.SetActive(false);

        // Кристалл «можно улучшить»: вращающийся ромб
        s.Arrow = Box(s.Top, glass, new Vector3(0f, 0.55f, 0f), Vector3.one * 0.2f, "Upgrade");
        s.Arrow.localRotation = Quaternion.Euler(45f, 45f, 0f);
        s.Arrow.gameObject.SetActive(false);

        // Венцы высоких уровней: 10+ и 20+ добавляют светящиеся пластины на крышу
        s.CrownA = Box(s.Top, glass, new Vector3(0f, 0.04f, 0f), new Vector3(0.55f, 0.04f, 0.55f), "CrownA");
        s.CrownB = Box(s.Top, markerMat, new Vector3(0f, 0.12f, 0f), new Vector3(0.3f, 0.04f, 0.3f), "CrownB");
        s.CrownA.gameObject.SetActive(false);
        s.CrownB.gameObject.SetActive(false);

        // Зона тапа: коробка по высоте здания (локальные размеры, масштаб применится сам)
        var col = go.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, s.Height * 0.6f, 0f);
        col.size = new Vector3(1.4f, s.Height * 1.2f + 0.4f, 1.4f);

        s.Model.gameObject.SetActive(false);
        return s;
    }

    // Вешает на здание готовую модель из библиотеки и возвращает её высоту.
    // Если модели нет, ставит простую коробку, чтобы игра оставалась играбельной
    float AttachModel(Slot s, int index)
    {
        var mesh = ModelLib.Get(ModelNames[index]);
        if (mesh == null)
        {
            Box(s.Model, glass, new Vector3(0f, 0.4f, 0f), new Vector3(0.9f, 0.8f, 0.9f));
            return 0.8f;
        }
        AttachMesh(s.Model, mesh, ModelFrost[index], null);
        return mesh.bounds.max.y;
    }

    // Рисует mesh на самом объекте parent (name == null) или на новом дочернем
    static void AttachMesh(Transform parent, Mesh mesh, float frost, string name)
    {
        var host = parent;
        if (name != null)
        {
            host = new GameObject(name).transform;
            host.SetParent(parent, false);
        }
        host.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        var mr = host.gameObject.AddComponent<MeshRenderer>();
        mr.sharedMaterial = ModelLib.NewMaterial(frost);
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    // ---------------------------------------------------------------- примитивы

    static Transform Box(Transform parent, Material mat, Vector3 pos, Vector3 size, string name = "Box")
    {
        var t = Fx.Prim(PrimitiveType.Cube, parent, mat, name);
        t.localPosition = pos;
        t.localScale = size;
        return t;
    }

    // ---------------------------------------------------------------- рабочие

    Worker MakeWorker(int i)
    {
        var root = new GameObject("Worker" + i).transform;
        root.SetParent(transform, false);
        var mesh = ModelLib.Get("worker");
        if (mesh != null) AttachMesh(root, mesh, 0f, "Body");
        root.localScale = Vector3.one * 0.9f;
        root.gameObject.SetActive(false);

        return new Worker
        {
            T = root,
            Target = 1 + i % (GameRules.BuildingCount - 1),
            K = (i * 0.37f) % 1f,
            Dir = i % 2 == 0 ? 1f : -1f,
            Side = (i % 2 == 0 ? 1f : -1f) * 0.18f,   // идут по разным краям дороги
            Speed = WorkerSpeed * (0.85f + 0.06f * i)
        };
    }

    void UpdateWorkers(float dt)
    {
        for (int i = 0; i < workers.Length; i++)
        {
            var w = workers[i];
            bool want = i < workerTarget;
            if (want != w.Active)
            {
                w.Active = want;
                w.T.gameObject.SetActive(want);
            }
            if (!want) continue;

            Vector3 site = Pos(w.Target);
            float len = site.magnitude;
            w.K += w.Dir * w.Speed * dt / Mathf.Max(len, 1f);
            if (w.K >= 1f) { w.K = 1f; w.Dir = -1f; }
            else if (w.K <= 0f)
            {
                // Вернулся к реактору: выбираем другое здание
                w.K = 0f;
                w.Dir = 1f;
                w.Target = UnityEngine.Random.Range(1, GameRules.BuildingCount);
            }

            Vector3 dir = site / len;
            Vector3 side = new Vector3(-dir.z, 0f, dir.x) * w.Side;
            float bob = Mathf.Abs(Mathf.Sin(Time.time * 7f + i)) * 0.04f;
            Vector3 p = dir * (len * Mathf.Lerp(0.15f, 0.8f, w.K)) + side;   // от площадки до площадки
            w.T.localPosition = new Vector3(p.x, 0.06f + bob, p.z);
            w.T.localRotation = Quaternion.LookRotation(dir * w.Dir);
        }
    }

    // ---------------------------------------------------------------- обновление

    // Доля готовности текущей стройки 0..1
    float BuildProgress()
    {
        int total = GameRules.BuildSeconds(state, state.buildIndex);
        if (total <= 0) return 1f;
        float left = Mathf.Max(0f, state.buildEndUnix - GameRules.Now);
        return Mathf.Clamp01(1f - left / total);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        float t = Time.time;

        // Окна горят тем слабее, чем меньше энергии. Яркость читает шейдер моделей
        float pulse = Mathf.Lerp(0.7f, 1.05f, Mathf.PingPong(t * 0.4f, 1f));
        Shader.SetGlobalFloat("_StellarGlow", pulse * Mathf.Lerp(0.12f, 1f, Power));
        markerMat.color = Fx.Cyan * Mathf.Lerp(0.4f, 1f, Mathf.PingPong(t * 0.8f, 1f));

        if (state != null)
        {
            float progress = state.buildIndex >= 1 ? BuildProgress() : 0f;
            for (int i = 1; i < slots.Length; i++) UpdateSlot(slots[i], i, progress, dt, t);
        }
        UpdateWorkers(dt);

        // Дрон кружит над всей картой
        float a = t * Mathf.PI * 2f / 14f;
        drone.localPosition = new Vector3(Mathf.Cos(a) * 5.5f, 3.2f + Mathf.Sin(a * 3f) * 0.2f, Mathf.Sin(a) * 5.5f);
    }

    void UpdateSlot(Slot s, int index, float progress, float dt, float t)
    {
        bool constructing = state.buildIndex == index;
        int level = GameRules.Level(state, index);

        // Модель появляется плавно; на первой стройке растёт вместе с прогрессом
        s.Appear = Mathf.MoveTowards(s.Appear, level > 0 || constructing ? 1f : 0f, dt * 1.5f);
        float lvlK = Mathf.Lerp(MinGrow, MaxGrow, Mathf.Clamp01((level - 1) / (float)(GameRules.MaxLevel - 1)));
        float target = constructing && level == 0 ? Mathf.Lerp(0.25f, 1f, progress) * MinGrow : lvlK;
        s.Grow = Mathf.Lerp(s.Grow, target, dt * GrowSmooth);

        float g = s.Grow * s.Appear;
        bool visible = g > 0.03f;
        s.Model.gameObject.SetActive(visible);
        if (visible) s.Model.localScale = Vector3.one * g;   // растёт равномерно, окна не вытягиваются

        float topY = s.Height * g;
        s.Top.localPosition = new Vector3(0f, topY, 0f);

        // Тень-клякса: чем выше здание, тем длиннее и дальше падает
        s.Blob.gameObject.SetActive(visible);
        if (visible)
        {
            float k = 0.85f + 0.3f * g;
            s.Blob.localScale = new Vector3(ModelScale * 1.9f * k, ModelScale * 1.6f * k, 1f);
            Vector3 off = new Vector3(0.12f, 0f, -0.42f) * (topY * ModelScale * 0.6f);
            s.Blob.localPosition = Pos(index) + off + new Vector3(0f, 0.12f, 0f);
        }

        // Свечение дышит; у здания без уровня выключено
        s.Glow.gameObject.SetActive(visible);
        if (visible)
        {
            float breathe = 1f + 0.18f * Mathf.Sin(t * 2f + s.Phase);
            s.Glow.localScale = Vector3.one * s.GlowSize * breathe;
            s.Glow.localPosition = s.GlowOffset * g;   // деталь на крыше растёт вместе со зданием
        }

        // Леса и искры на время стройки
        for (int i = 0; i < s.Poles.Length; i++)
        {
            var p = s.Poles[i];
            p.gameObject.SetActive(constructing);
            if (!constructing) continue;
            float h = topY + 0.45f;
            p.localScale = new Vector3(0.05f, h, 0.05f);
            float half = 0.55f * g + 0.15f;   // леса шире растущего здания
            p.localPosition = new Vector3((i & 1) == 0 ? -half : half, h * 0.5f, (i & 2) == 0 ? -half : half);
        }
        s.Sparks.gameObject.SetActive(constructing);
        s.BarBg.gameObject.SetActive(constructing);
        s.BarFill.gameObject.SetActive(constructing);
        if (constructing)
        {
            s.SparkMat.color = new Color(1f, 0.6f, 0.1f, 0.4f + 0.5f * UnityEngine.Random.value);
            s.Sparks.localScale = Vector3.one * (0.4f + 0.5f * UnityEngine.Random.value);
            s.Sparks.localPosition = new Vector3(UnityEngine.Random.Range(-0.4f, 0.4f), 0.1f, UnityEngine.Random.Range(-0.4f, 0.4f));
            // Заливка растёт слева направо в плоскости экрана
            const float full = 0.86f;
            s.BarFill.localScale = new Vector3(Mathf.Max(0.01f, full * progress), 0.06f, 0.04f);
            // Направление «вправо по экрану» переводим в локальные оси здания: корень повёрнут к реактору
            Vector3 right = s.Top.InverseTransformDirection(camRight);
            s.BarFill.localPosition = new Vector3(0f, 0.7f, 0f) + right * (-full * 0.5f + full * progress * 0.5f);
        }

        // Кристалл «можно улучшить» висит и вращается, пока здание свободно для стройки
        bool arrow = s.CanUpgrade && !constructing;
        s.Arrow.gameObject.SetActive(arrow);
        if (arrow)
        {
            s.Arrow.localPosition = new Vector3(0f, 0.55f + 0.08f * Mathf.Sin(t * 2.5f + s.Phase), 0f);
            s.Arrow.Rotate(0f, 90f * dt, 0f, Space.World);
        }

        // Венцы высоких уровней
        s.CrownA.gameObject.SetActive(visible && level >= 10);
        s.CrownB.gameObject.SetActive(visible && level >= 20);
    }
}
