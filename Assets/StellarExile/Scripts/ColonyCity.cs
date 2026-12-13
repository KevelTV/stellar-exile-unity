using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Колония: платформа с реактором в центре и 9 зданиями по кругу, каждое со своим силуэтом.
// Состояния здания: площадка (уровень 0, можно построить), готово (растёт с уровнем),
// стройка (леса, искры, полоска прогресса). Над зданием, которое можно улучшить, висит кристалл.
// По кольцевой дороге ходят рабочие: чем больше жителей, тем их больше (до MaxWorkers).
// Всё собрано из примитивов, свои модели можно подменить позже, не трогая логику слотов
public class ColonyCity : MonoBehaviour
{
    // --- Настройки: двигай, чтобы подогнать вид ---
    const float RingRadius = 2.35f;     // радиус кольца зданий
    const float RoadRadius = 3.12f;     // радиус дороги, по которой ходят рабочие
    const float StartAngle = 20f;       // с какого угла (градусы) расставляем здания
    const int MaxWorkers = 6;
    const float WorkerSpeed = 0.32f;    // радиан в секунду
    const float MinGrow = 0.75f;        // высота здания 1 уровня относительно базовой
    const float MaxGrow = 1.6f;         // высота здания максимального уровня
    const float GrowSmooth = 4f;        // плавность роста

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

        public void OnPointerClick(PointerEventData e) => Clicked?.Invoke(Index);
    }

    // Рабочий на дороге
    class Worker
    {
        public Transform T;
        public float Angle, Dir, Speed;
        public bool Active;
    }

    GameState state;
    Camera cam;
    Quaternion camRot;
    Vector3 camRight;
    readonly Slot[] slots = new Slot[GameRules.BuildingCount];   // индекс 0 (реактор) пустой
    readonly Worker[] workers = new Worker[MaxWorkers];
    int workerTarget;
    Transform drone;

    // Материалы: общие для всех зданий
    Material hull, hullDark, hullLight, rust, olive, tank, red, glass, warn, fire, padMat;
    Material windowMat, markerMat;

    public void Build(Camera camera)
    {
        cam = camera;
        camRot = cam.transform.rotation;
        camRight = camRot * Vector3.right;

        hull = Fx.Solid(Fx.Hex(0x5B6B80));
        hullDark = Fx.Solid(Fx.Hex(0x2C3645));
        hullLight = Fx.Solid(Fx.Hex(0x9FB4C4));
        rust = Fx.Solid(Fx.Hex(0x8A5A3C));
        olive = Fx.Solid(Fx.Hex(0x66784F));
        tank = Fx.Solid(Fx.Hex(0x7A8794));
        red = Fx.Solid(Fx.Hex(0xE53935), false);
        glass = Fx.Solid(Fx.Cyan, false);
        warn = Fx.Solid(Fx.Hex(0xFF9800));
        fire = Fx.Solid(Fx.Hex(0xFF6D00), false);
        padMat = Fx.Solid(Fx.Hex(0x1B2533));
        windowMat = Fx.Solid(Fx.Amber, false);
        markerMat = Fx.Solid(Fx.Cyan, false);

        // Платформа и колонна под реактором
        var ground = Fx.Prim(PrimitiveType.Cylinder, transform, Fx.Solid(Fx.Hex(0x16202E)), "Platform");
        ground.localScale = new Vector3(6.8f, 0.1f, 6.8f);
        ground.localPosition = new Vector3(0f, -0.1f, 0f);

        var pillar = Fx.Prim(PrimitiveType.Cylinder, transform, Fx.Solid(Fx.Hex(0x263850)), "Pillar");
        pillar.localScale = new Vector3(0.35f, 0.8f, 0.35f);
        pillar.localPosition = new Vector3(0f, 0.8f, 0f);

        // Светящаяся кольцевая дорога лежит на платформе
        var road = Fx.Ring(transform, new Color(0f, 0.9f, 1f, 0.35f), RoadRadius, 0.05f, "Road");
        road.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        road.transform.localPosition = new Vector3(0f, 0.02f, 0f);

        // Здания по кругу. Индекс 0 — реактор, он висит в центре сам по себе
        int n = GameRules.BuildingCount - 1;
        for (int i = 1; i <= n; i++)
            slots[i] = MakeSlot(i, StartAngle + (i - 1) * 360f / n);

        for (int i = 0; i < workers.Length; i++) workers[i] = MakeWorker(i);

        drone = Fx.Prim(PrimitiveType.Sphere, transform, Fx.Solid(Fx.Red, false), "Drone");
        drone.localScale = Vector3.one * 0.16f;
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

    // Точка над зданием для вспышки завершения стройки
    public Vector3 PositionOf(int index)
    {
        if (index < 1 || index >= slots.Length) return transform.position + Vector3.up;
        var s = slots[index];
        return s.transform.position + Vector3.up * (s.Height * s.Grow * 0.5f);
    }

    void OnSlotClicked(int index) => BuildingTapped?.Invoke(index);

    // ---------------------------------------------------------------- слоты

    Slot MakeSlot(int index, float angleDeg)
    {
        var go = new GameObject("Slot_" + GameRules.Names[index]);
        go.transform.SetParent(transform, false);
        float a = angleDeg * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
        go.transform.localPosition = dir * RingRadius;
        go.transform.localRotation = Quaternion.LookRotation(-dir);   // лицом к центру

        var s = go.AddComponent<Slot>();
        s.Index = index;
        s.Clicked = OnSlotClicked;
        s.Phase = index * 1.7f;

        // Площадка с мигающими угловыми маркерами. Видна всегда: на ней стоит здание или она ждёт стройки
        Box(go.transform, padMat, new Vector3(0f, 0.03f, 0f), new Vector3(1.3f, 0.06f, 1.3f));
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
                Box(go.transform, markerMat, new Vector3(sx * 0.6f, 0.07f, sz * 0.6f), new Vector3(0.14f, 0.04f, 0.14f));

        s.Model = new GameObject("Model").transform;
        s.Model.SetParent(go.transform, false);
        s.Top = new GameObject("Top").transform;
        s.Top.SetParent(go.transform, false);

        s.GlowColor = Fx.Cyan;
        s.Height = BuildModel(s, index);

        // Свечение здания на «макушке»
        s.GlowMat = Fx.Glow(new Color(s.GlowColor.r, s.GlowColor.g, s.GlowColor.b, 0.55f));
        s.Glow = Fx.Prim(PrimitiveType.Quad, s.Top, s.GlowMat, "Glow");
        s.Glow.rotation = camRot;
        s.Glow.localPosition = s.GlowOffset;
        s.Glow.localScale = Vector3.one * s.GlowSize;

        // Леса: четыре стойки по углам и перекладины сверху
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

        // Зона тапа: коробка по высоте здания
        var col = go.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, s.Height * 0.6f, 0f);
        col.size = new Vector3(1.3f, s.Height * 1.2f + 0.4f, 1.3f);

        s.Model.gameObject.SetActive(false);
        return s;
    }

    // Собирает силуэт здания из примитивов и возвращает его высоту
    float BuildModel(Slot s, int index)
    {
        Transform m = s.Model;
        switch (index)
        {
            case GameRules.Scrapyard:   // свалка: ящики и кран
                Box(m, rust, new Vector3(-0.25f, 0.25f, -0.15f), new Vector3(0.5f, 0.5f, 0.5f));
                Box(m, hullDark, new Vector3(0.2f, 0.18f, 0.2f), new Vector3(0.4f, 0.36f, 0.4f));
                Box(m, rust, new Vector3(-0.2f, 0.65f, -0.1f), new Vector3(0.35f, 0.3f, 0.35f)).localRotation = Quaternion.Euler(0f, 20f, 0f);
                Box(m, warn, new Vector3(0.4f, 0.55f, -0.3f), new Vector3(0.08f, 1.1f, 0.08f));
                Box(m, warn, new Vector3(0.1f, 1.05f, -0.3f), new Vector3(0.7f, 0.07f, 0.07f));
                Box(m, hullDark, new Vector3(-0.2f, 0.9f, -0.3f), new Vector3(0.04f, 0.2f, 0.04f));
                s.GlowColor = Fx.Amber; s.GlowOffset = new Vector3(0.4f, 0.05f, -0.3f); s.GlowSize = 0.9f;
                return 1.1f;

            case GameRules.Refinery:    // топливный завод: баки и трубы
                Cyl(m, tank, new Vector3(-0.25f, 0.5f, 0f), 0.55f, 1f);
                Cyl(m, tank, new Vector3(0.3f, 0.4f, 0.15f), 0.5f, 0.8f);
                Cyl(m, glass, new Vector3(-0.25f, 0.78f, 0f), 0.58f, 0.06f);
                Box(m, hullDark, new Vector3(0.03f, 0.25f, 0.08f), new Vector3(0.5f, 0.1f, 0.1f));
                Box(m, hullDark, new Vector3(0f, 0.12f, -0.35f), new Vector3(0.9f, 0.24f, 0.3f));
                s.GlowColor = Fx.Cyan; s.GlowOffset = new Vector3(-0.25f, 0.05f, 0f); s.GlowSize = 1.0f;
                return 1.0f;

            case GameRules.Barracks:    // казарма: длинный корпус и флаг
                Box(m, hull, new Vector3(0f, 0.25f, 0f), new Vector3(1.15f, 0.5f, 0.7f));
                Box(m, hullDark, new Vector3(0f, 0.53f, 0f), new Vector3(1.2f, 0.08f, 0.75f));
                Box(m, red, new Vector3(0f, 0.3f, 0.355f), new Vector3(1.0f, 0.1f, 0.02f));
                Box(m, hullDark, new Vector3(0.35f, 0.2f, 0.355f), new Vector3(0.22f, 0.35f, 0.02f));
                Box(m, hullDark, new Vector3(-0.5f, 0.85f, -0.25f), new Vector3(0.04f, 0.6f, 0.04f));
                Box(m, red, new Vector3(-0.4f, 1.05f, -0.25f), new Vector3(0.2f, 0.12f, 0.02f));
                s.GlowColor = Fx.Red; s.GlowOffset = new Vector3(-0.5f, 0.0f, -0.25f); s.GlowSize = 0.7f;
                return 1.15f;

            case GameRules.Camp:        // лагерь подготовки: две палатки и костёр
                Tent(m, new Vector3(-0.3f, 0f, 0.1f));
                Tent(m, new Vector3(0.3f, 0f, 0.25f));
                Cyl(m, hullDark, new Vector3(0.05f, 0.05f, -0.35f), 0.25f, 0.1f);
                s.GlowColor = Fx.Hex(0xFF6D00); s.GlowOffset = new Vector3(0.05f, -0.4f, -0.35f); s.GlowSize = 0.9f;
                return 0.55f;

            case GameRules.Lab:         // лаборатория: корпус и стеклянный купол
                Box(m, hull, new Vector3(0f, 0.22f, 0f), new Vector3(0.95f, 0.44f, 0.95f));
                Cyl(m, hullDark, new Vector3(0f, 0.46f, 0f), 0.85f, 0.06f);
                Ball(m, glass, new Vector3(0f, 0.5f, 0f), 0.75f);
                Box(m, hullDark, new Vector3(0.38f, 0.6f, 0.38f), new Vector3(0.05f, 0.4f, 0.05f));
                s.GlowColor = Fx.Cyan; s.GlowOffset = new Vector3(0f, -0.05f, 0f); s.GlowSize = 1.3f;
                return 0.9f;

            case GameRules.Infirmary:   // лазарет: светлый корпус и красный крест на крыше
                Box(m, hullLight, new Vector3(0f, 0.28f, 0f), new Vector3(1.0f, 0.56f, 0.9f));
                Box(m, red, new Vector3(0f, 0.585f, 0f), new Vector3(0.5f, 0.04f, 0.14f));
                Box(m, red, new Vector3(0f, 0.585f, 0f), new Vector3(0.14f, 0.04f, 0.5f));
                Box(m, glass, new Vector3(0f, 0.2f, 0.455f), new Vector3(0.3f, 0.3f, 0.02f));
                s.GlowColor = Fx.Cyan; s.GlowOffset = new Vector3(0f, 0.05f, 0f); s.GlowSize = 0.9f;
                return 0.6f;

            case GameRules.Furnace:     // печь: тёмный корпус, огонь и труба
                Box(m, hullDark, new Vector3(0f, 0.3f, 0f), new Vector3(0.95f, 0.6f, 0.85f));
                Box(m, fire, new Vector3(0f, 0.25f, 0.43f), new Vector3(0.4f, 0.22f, 0.02f));
                Cyl(m, hull, new Vector3(0.25f, 0.85f, -0.15f), 0.3f, 0.9f);
                Cyl(m, hullDark, new Vector3(0.25f, 1.32f, -0.15f), 0.38f, 0.08f);
                s.GlowColor = Fx.Hex(0xFF6D00); s.GlowOffset = new Vector3(0.25f, 0.1f, -0.15f); s.GlowSize = 1.1f;
                return 1.35f;

            case GameRules.Housing:     // жилой блок: ярусы с окнами
                Box(m, hull, new Vector3(0f, 0.3f, 0f), new Vector3(1.0f, 0.6f, 0.9f));
                Box(m, hullLight, new Vector3(0.05f, 0.8f, 0f), new Vector3(0.85f, 0.4f, 0.8f));
                Box(m, hull, new Vector3(0.1f, 1.15f, 0f), new Vector3(0.6f, 0.3f, 0.7f));
                Box(m, windowMat, new Vector3(0f, 0.35f, 0.455f), new Vector3(0.7f, 0.12f, 0.02f));
                Box(m, windowMat, new Vector3(0.05f, 0.85f, 0.405f), new Vector3(0.6f, 0.1f, 0.02f));
                Box(m, windowMat, new Vector3(0.505f, 0.4f, 0f), new Vector3(0.02f, 0.12f, 0.6f));
                s.GlowColor = Fx.Amber; s.GlowOffset = new Vector3(0.1f, 0.05f, 0f); s.GlowSize = 0.9f;
                return 1.3f;

            default:                    // маяк: высокая башня с пульсирующей головой
                Cyl(m, hullDark, new Vector3(0f, 0.1f, 0f), 0.8f, 0.2f);
                Cyl(m, hull, new Vector3(0f, 0.9f, 0f), 0.22f, 1.6f);
                Cyl(m, glass, new Vector3(0f, 1.0f, 0f), 0.4f, 0.05f);
                Ball(m, glass, new Vector3(0f, 1.85f, 0f), 0.32f);
                s.GlowColor = Fx.Cyan; s.GlowOffset = new Vector3(0f, -0.15f, 0f); s.GlowSize = 2.2f;
                return 2.0f;
        }
    }

    // Палатка: два наклонных листа
    void Tent(Transform parent, Vector3 center)
    {
        Box(parent, olive, center + new Vector3(-0.13f, 0.22f, 0f), new Vector3(0.45f, 0.04f, 0.6f)).localRotation = Quaternion.Euler(0f, 0f, 40f);
        Box(parent, olive, center + new Vector3(0.13f, 0.22f, 0f), new Vector3(0.45f, 0.04f, 0.6f)).localRotation = Quaternion.Euler(0f, 0f, -40f);
    }

    // ---------------------------------------------------------------- примитивы

    static Transform Box(Transform parent, Material mat, Vector3 pos, Vector3 size, string name = "Box")
    {
        var t = Fx.Prim(PrimitiveType.Cube, parent, mat, name);
        t.localPosition = pos;
        t.localScale = size;
        return t;
    }

    // Цилиндр: diameter — толщина, height — полная высота (у Unity цилиндр высотой 2 при масштабе 1)
    static Transform Cyl(Transform parent, Material mat, Vector3 pos, float diameter, float height)
    {
        var t = Fx.Prim(PrimitiveType.Cylinder, parent, mat, "Cyl");
        t.localPosition = pos;
        t.localScale = new Vector3(diameter, height * 0.5f, diameter);
        return t;
    }

    static Transform Ball(Transform parent, Material mat, Vector3 pos, float diameter)
    {
        var t = Fx.Prim(PrimitiveType.Sphere, parent, mat, "Ball");
        t.localPosition = pos;
        t.localScale = Vector3.one * diameter;
        return t;
    }

    // ---------------------------------------------------------------- рабочие

    Worker MakeWorker(int i)
    {
        var root = new GameObject("Worker" + i).transform;
        root.SetParent(transform, false);
        var body = Fx.Prim(PrimitiveType.Capsule, root, Fx.Solid(Fx.Hex(0xFF8A3D)), "Body");
        body.localPosition = new Vector3(0f, 0.15f, 0f);
        body.localScale = new Vector3(0.13f, 0.12f, 0.13f);
        var head = Fx.Prim(PrimitiveType.Sphere, root, Fx.Solid(Fx.Cyan, false), "Visor");
        head.localPosition = new Vector3(0f, 0.31f, 0f);
        head.localScale = Vector3.one * 0.1f;
        root.gameObject.SetActive(false);

        return new Worker
        {
            T = root,
            Angle = i * (Mathf.PI * 2f / MaxWorkers),
            Dir = i % 2 == 0 ? 1f : -1f,
            Speed = 0.8f + 0.1f * i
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

            w.Angle += w.Dir * w.Speed * WorkerSpeed * dt;
            float bob = Mathf.Abs(Mathf.Sin(Time.time * 6f + i)) * 0.03f;
            w.T.localPosition = new Vector3(Mathf.Cos(w.Angle) * RoadRadius, 0.02f + bob, Mathf.Sin(w.Angle) * RoadRadius);

            // Лицом по ходу движения: касательная к окружности
            Vector3 tangent = new Vector3(-Mathf.Sin(w.Angle), 0f, Mathf.Cos(w.Angle)) * w.Dir;
            w.T.localRotation = Quaternion.LookRotation(tangent);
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

        // Окна горят тем слабее, чем меньше энергии
        float pulse = Mathf.Lerp(0.35f, 1f, Mathf.PingPong(t * 0.5f, 1f));
        windowMat.color = Fx.Amber * (pulse * Mathf.Lerp(0.15f, 1f, Power));
        markerMat.color = Fx.Cyan * Mathf.Lerp(0.4f, 1f, Mathf.PingPong(t * 0.8f, 1f));

        if (state != null)
        {
            float progress = state.buildIndex >= 1 ? BuildProgress() : 0f;
            for (int i = 1; i < slots.Length; i++) UpdateSlot(slots[i], i, progress, dt, t);
        }
        UpdateWorkers(dt);

        float a = t * Mathf.PI * 2f / 10f;
        drone.localPosition = new Vector3(Mathf.Cos(a) * 3f, 2.8f + Mathf.Sin(a * 3f) * 0.2f, Mathf.Sin(a) * 3f);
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
        if (visible) s.Model.localScale = new Vector3(1f, g, 1f);

        float topY = s.Height * g;
        s.Top.localPosition = new Vector3(0f, topY, 0f);

        // Свечение дышит; у здания без уровня выключено
        s.Glow.gameObject.SetActive(visible);
        if (visible)
        {
            float breathe = 1f + 0.18f * Mathf.Sin(t * 2f + s.Phase);
            s.Glow.localScale = Vector3.one * s.GlowSize * breathe;
        }

        // Леса и искры на время стройки
        for (int i = 0; i < s.Poles.Length; i++)
        {
            var p = s.Poles[i];
            p.gameObject.SetActive(constructing);
            if (!constructing) continue;
            float h = topY + 0.45f;
            p.localScale = new Vector3(0.05f, h, 0.05f);
            p.localPosition = new Vector3((i & 1) == 0 ? -0.62f : 0.62f, h * 0.5f, (i & 2) == 0 ? -0.62f : 0.62f);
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
            // Направление «вправо по экрану» переводим в локальные оси здания: корень повёрнут к центру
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
