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
    const float ModelScale = 1.35f;   // размер зданий: крупно, чтобы читались на телефоне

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
    const float MinGrow = 0.75f;        // высота здания 1 уровня относительно базовой
    const float MaxGrow = 1.6f;         // высота здания максимального уровня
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

    // Материалы: общие для всех зданий, поэтому хорошо батчатся
    Material hull, hullDark, hullLight, roof, rust, olive, tank, frost, red, glass, warn, fire, padMat, blobMat;
    Material windowMat, markerMat;

    public void Build(Camera camera)
    {
        camRot = camera.transform.rotation;
        camRight = camRot * Vector3.right;

        hull = Fx.Solid(Fx.Hex(0x7C96B8));
        hullDark = Fx.Solid(Fx.Hex(0x3D506E));
        hullLight = Fx.Solid(Fx.Hex(0xC3D5E8));
        roof = Fx.Solid(Fx.Hex(0x56477F));
        rust = Fx.Solid(Fx.Hex(0xD0794B));
        olive = Fx.Solid(Fx.Hex(0x86A765));
        tank = Fx.Solid(Fx.Hex(0x9DB2C6));
        frost = Fx.Solid(Fx.Hex(0xE8F1FB));
        red = Fx.Solid(Fx.Hex(0xF0525A), false);
        glass = Fx.Solid(Fx.Cyan, false);
        warn = Fx.Solid(Fx.Hex(0xFFB02E));
        fire = Fx.Solid(Fx.Hex(0xFF7A1A), false);
        padMat = Fx.Solid(Fx.Hex(0x30435F));
        blobMat = Fx.Blob(0.42f);
        windowMat = Fx.Solid(Fx.Amber, false);
        markerMat = Fx.Solid(Fx.Cyan, false);

        // Земля, дороги и декор строятся один раз
        var sites = new Vector3[GameRules.BuildingCount];
        for (int i = 0; i < sites.Length; i++) sites[i] = Pos(i);
        ColonyGround.Build(transform, sites, MapRadius);

        // Основание реактора: ступенчатый барабан с неоновым кольцом и колонна под светящимся ядром
        Cyl(transform, hullDark, new Vector3(0f, 0.15f, 0f), 2.4f, 0.3f);
        Cyl(transform, hull, new Vector3(0f, 0.5f, 0f), 1.8f, 0.4f);
        Cyl(transform, glass, new Vector3(0f, 0.72f, 0f), 1.86f, 0.05f);
        Cyl(transform, hull, new Vector3(0f, 1.3f, 0f), 0.5f, 1.2f);
        var rb = Fx.Prim(PrimitiveType.Quad, transform, blobMat, "ReactorBlob");
        rb.localPosition = new Vector3(0.25f, 0.085f, -0.45f);
        rb.localRotation = Quaternion.Euler(90f, 0f, 0f);
        rb.localScale = new Vector3(3.6f, 3.2f, 1f);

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
        go.transform.localRotation = Quaternion.LookRotation(-pos.normalized);   // лицом к реактору
        go.transform.localScale = Vector3.one * ModelScale;

        var s = go.AddComponent<Slot>();
        s.Index = index;
        s.Clicked = OnSlotClicked;
        s.Phase = index * 1.7f;

        // Площадка с мигающими угловыми маркерами. Видна всегда: на ней стоит здание или она ждёт стройки
        Box(go.transform, padMat, new Vector3(0f, 0.06f, 0f), new Vector3(1.3f, 0.06f, 1.3f));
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

        s.GlowColor = Fx.Cyan;
        s.Height = BuildModel(s, index);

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

    // Собирает силуэт здания из примитивов и возвращает его высоту. Иней на крышах даёт мультяшный вид
    float BuildModel(Slot s, int index)
    {
        Transform m = s.Model;
        switch (index)
        {
            case GameRules.Scrapyard:   // свалка: ящики и кран
                Box(m, rust, new Vector3(-0.25f, 0.25f, -0.15f), new Vector3(0.5f, 0.5f, 0.5f));
                Box(m, frost, new Vector3(-0.25f, 0.52f, -0.15f), new Vector3(0.44f, 0.06f, 0.44f));
                Box(m, hullDark, new Vector3(0.2f, 0.18f, 0.2f), new Vector3(0.4f, 0.36f, 0.4f));
                Box(m, frost, new Vector3(0.2f, 0.38f, 0.2f), new Vector3(0.34f, 0.05f, 0.34f));
                Box(m, rust, new Vector3(-0.2f, 0.65f, -0.1f), new Vector3(0.35f, 0.3f, 0.35f)).localRotation = Quaternion.Euler(0f, 20f, 0f);
                Box(m, warn, new Vector3(0.4f, 0.55f, -0.3f), new Vector3(0.08f, 1.1f, 0.08f));
                Box(m, warn, new Vector3(0.1f, 1.05f, -0.3f), new Vector3(0.7f, 0.07f, 0.07f));
                Box(m, hullDark, new Vector3(-0.2f, 0.9f, -0.3f), new Vector3(0.04f, 0.2f, 0.04f));
                s.GlowColor = Fx.Amber; s.GlowOffset = new Vector3(0.4f, 0.05f, -0.3f); s.GlowSize = 0.9f;
                return 1.1f;

            case GameRules.Refinery:    // топливный завод: баки, трубы, окошко
                Cyl(m, tank, new Vector3(-0.25f, 0.5f, 0f), 0.55f, 1f);
                Cyl(m, frost, new Vector3(-0.25f, 1.02f, 0f), 0.5f, 0.06f);
                Cyl(m, tank, new Vector3(0.3f, 0.4f, 0.15f), 0.5f, 0.8f);
                Cyl(m, frost, new Vector3(0.3f, 0.82f, 0.15f), 0.46f, 0.06f);
                Cyl(m, glass, new Vector3(-0.25f, 0.78f, 0f), 0.58f, 0.06f);
                Box(m, hullDark, new Vector3(0.03f, 0.25f, 0.08f), new Vector3(0.5f, 0.1f, 0.1f));
                Box(m, hullDark, new Vector3(0f, 0.12f, -0.35f), new Vector3(0.9f, 0.24f, 0.3f));
                Box(m, windowMat, new Vector3(0f, 0.14f, -0.5f), new Vector3(0.5f, 0.08f, 0.02f));
                s.GlowColor = Fx.Cyan; s.GlowOffset = new Vector3(-0.25f, 0.05f, 0f); s.GlowSize = 1.0f;
                return 1.05f;

            case GameRules.Barracks:    // казарма: длинный корпус, фиолетовая крыша, флаг
                Box(m, hull, new Vector3(0f, 0.25f, 0f), new Vector3(1.15f, 0.5f, 0.7f));
                Box(m, roof, new Vector3(0f, 0.54f, 0f), new Vector3(1.25f, 0.1f, 0.8f));
                Box(m, frost, new Vector3(0f, 0.61f, 0f), new Vector3(1.15f, 0.06f, 0.7f));
                Box(m, red, new Vector3(0f, 0.3f, 0.355f), new Vector3(1.0f, 0.1f, 0.02f));
                Box(m, hullDark, new Vector3(0.35f, 0.2f, 0.355f), new Vector3(0.22f, 0.35f, 0.02f));
                Box(m, windowMat, new Vector3(-0.25f, 0.34f, 0.358f), new Vector3(0.22f, 0.12f, 0.02f));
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
                Box(m, windowMat, new Vector3(0f, 0.2f, 0.48f), new Vector3(0.5f, 0.14f, 0.02f));
                Cyl(m, roof, new Vector3(0f, 0.46f, 0f), 0.88f, 0.08f);
                Ball(m, glass, new Vector3(0f, 0.5f, 0f), 0.75f);
                Box(m, hullDark, new Vector3(0.38f, 0.6f, 0.38f), new Vector3(0.05f, 0.4f, 0.05f));
                s.GlowColor = Fx.Cyan; s.GlowOffset = new Vector3(0f, -0.05f, 0f); s.GlowSize = 1.3f;
                return 0.9f;

            case GameRules.Infirmary:   // лазарет: светлый корпус и красный крест на крыше
                Box(m, hullLight, new Vector3(0f, 0.28f, 0f), new Vector3(1.0f, 0.56f, 0.9f));
                Box(m, red, new Vector3(0f, 0.585f, 0f), new Vector3(0.5f, 0.04f, 0.14f));
                Box(m, red, new Vector3(0f, 0.585f, 0f), new Vector3(0.14f, 0.04f, 0.5f));
                Box(m, frost, new Vector3(0.36f, 0.6f, 0.3f), new Vector3(0.22f, 0.05f, 0.22f));
                Box(m, glass, new Vector3(0f, 0.2f, 0.455f), new Vector3(0.3f, 0.3f, 0.02f));
                s.GlowColor = Fx.Cyan; s.GlowOffset = new Vector3(0f, 0.05f, 0f); s.GlowSize = 0.9f;
                return 0.6f;

            case GameRules.Furnace:     // печь: тёмный корпус, огонь и труба (горячая, без инея)
                Box(m, hullDark, new Vector3(0f, 0.3f, 0f), new Vector3(0.95f, 0.6f, 0.85f));
                Box(m, fire, new Vector3(0f, 0.25f, 0.43f), new Vector3(0.4f, 0.22f, 0.02f));
                Cyl(m, hull, new Vector3(0.25f, 0.85f, -0.15f), 0.3f, 0.9f);
                Cyl(m, hullDark, new Vector3(0.25f, 1.32f, -0.15f), 0.38f, 0.08f);
                s.GlowColor = Fx.Hex(0xFF6D00); s.GlowOffset = new Vector3(0.25f, 0.1f, -0.15f); s.GlowSize = 1.1f;
                return 1.35f;

            case GameRules.Housing:     // жилой блок: ярусы с тёплыми окнами и инеем на крыше
                Box(m, hull, new Vector3(0f, 0.3f, 0f), new Vector3(1.0f, 0.6f, 0.9f));
                Box(m, hullLight, new Vector3(0.05f, 0.8f, 0f), new Vector3(0.85f, 0.4f, 0.8f));
                Box(m, hull, new Vector3(0.1f, 1.15f, 0f), new Vector3(0.6f, 0.3f, 0.7f));
                Box(m, frost, new Vector3(0.1f, 1.33f, 0f), new Vector3(0.66f, 0.07f, 0.76f));
                Box(m, windowMat, new Vector3(0f, 0.35f, 0.455f), new Vector3(0.7f, 0.12f, 0.02f));
                Box(m, windowMat, new Vector3(0.05f, 0.85f, 0.405f), new Vector3(0.6f, 0.1f, 0.02f));
                Box(m, windowMat, new Vector3(0.505f, 0.4f, 0f), new Vector3(0.02f, 0.12f, 0.6f));
                s.GlowColor = Fx.Amber; s.GlowOffset = new Vector3(0.1f, 0.05f, 0f); s.GlowSize = 0.9f;
                return 1.4f;

            default:                    // маяк: высокая башня с пульсирующей головой
                Cyl(m, hullDark, new Vector3(0f, 0.1f, 0f), 0.8f, 0.2f);
                Cyl(m, hull, new Vector3(0f, 0.9f, 0f), 0.22f, 1.6f);
                Cyl(m, glass, new Vector3(0f, 1.0f, 0f), 0.4f, 0.05f);
                Ball(m, glass, new Vector3(0f, 1.85f, 0f), 0.32f);
                s.GlowColor = Fx.Cyan; s.GlowOffset = new Vector3(0f, -0.15f, 0f); s.GlowSize = 2.2f;
                return 2.0f;
        }
    }

    // Палатка: два наклонных листа и иней на коньке
    void Tent(Transform parent, Vector3 center)
    {
        Box(parent, olive, center + new Vector3(-0.13f, 0.22f, 0f), new Vector3(0.45f, 0.04f, 0.6f)).localRotation = Quaternion.Euler(0f, 0f, 40f);
        Box(parent, olive, center + new Vector3(0.13f, 0.22f, 0f), new Vector3(0.45f, 0.04f, 0.6f)).localRotation = Quaternion.Euler(0f, 0f, -40f);
        Box(parent, frost, center + new Vector3(0f, 0.4f, 0f), new Vector3(0.12f, 0.05f, 0.62f));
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
        body.localPosition = new Vector3(0f, 0.2f, 0f);
        body.localScale = new Vector3(0.18f, 0.16f, 0.18f);
        var head = Fx.Prim(PrimitiveType.Sphere, root, Fx.Solid(Fx.Cyan, false), "Visor");
        head.localPosition = new Vector3(0f, 0.42f, 0f);
        head.localScale = Vector3.one * 0.14f;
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
        if (visible) s.Model.localScale = new Vector3(1f, g, 1f);

        float topY = s.Height * g;
        s.Top.localPosition = new Vector3(0f, topY, 0f);

        // Тень-клякса: чем выше здание, тем длиннее и дальше падает
        s.Blob.gameObject.SetActive(visible);
        if (visible)
        {
            float k = 0.85f + 0.3f * g;
            s.Blob.localScale = new Vector3(2.6f * k, 2.2f * k, 1f);
            Vector3 off = new Vector3(0.12f, 0f, -0.42f) * (topY * ModelScale * 0.6f);
            s.Blob.localPosition = Pos(index) + off + new Vector3(0f, 0.085f, 0f);
        }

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
