import sys

def patch(path, pairs):
    t = open(path, encoding='utf-8').read()
    for old, new in pairs:
        if t.count(old) != 1:
            sys.exit("НЕ НАЙДЕНО в %s: %r" % (path, old[:60]))
        t = t.replace(old, new)
    open(path, 'w', encoding='utf-8').write(t)
    print("OK", path)

patch('SaveSystem.cs', [
    ("public long lastSeenUnix;",
     "public long lastSeenUnix;\n    public long wheelDay = -1;    // день последнего спина колеса"),
])

CAL = '''public static long Now => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    // --- Календарь событий (0 = Пн ... 6 = Вс) ---
    static readonly string[] Calendar =
    {
        "Пн: Охота на Левиафана", "Вт: Колесо Сингулярности", "Ср: Оборона Базы",
        "Чт: Охота на Левиафана", "Пт: Колесо Сингулярности", "Сб: Оборона Базы", "Вс: Всё сразу!"
    };
    public static int Weekday => ((int)System.DateTime.Now.DayOfWeek + 6) % 7;
    public static long Today => System.DateTime.Now.Date.Ticks / System.TimeSpan.TicksPerDay;
    public static bool LeviathanDay => Weekday == 0 || Weekday == 3 || Weekday == 6;
    public static bool WheelDay => Weekday == 1 || Weekday == 4 || Weekday == 6;
    public static bool DefenseDay => Weekday == 2 || Weekday == 5 || Weekday == 6;
    public static int HuntMult => LeviathanDay ? 2 : 1;
    public static float DefenseMult => DefenseDay ? 0.5f : 1f;
    public static string EventToday => Calendar[Weekday];

    public static bool WheelReady(GameState s) => WheelDay && s.wheelDay != Today;

    // Возвращает текст приза или null, если колесо недоступно
    public static string Spin(GameState s)
    {
        if (!WheelReady(s)) return null;
        s.wheelDay = Today;
        int l = s.reactorLevel;
        switch (Random.Range(0, 4))
        {
            case 0:
                s.gold += 20 + 5 * l;
                return "+" + (20 + 5 * l) + " ЗОЛОТА";
            case 1:
                s.scrap += 1000 * l;
                return "+" + Fmt(1000 * l) + " ЛОМА";
            case 2:
                s.fuel += 400 * l;
                return "+" + Fmt(400 * l) + " ТОПЛИВА";
            default:
                s.heroXp += 200 * l;
                return "+" + Fmt(200 * l) + " ОПЫТА";
        }
    }'''

patch('GameRules.cs', [
    ("public static long Now => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();", CAL),
    ("s.scrap += 300 * level;", "s.scrap += 300 * level * HuntMult;"),
    ("s.fuel += 100 * level;", "s.fuel += 100 * level * HuntMult;"),
    ("s.heroXp += 30 * level;", "s.heroXp += 30 * level * HuntMult;"),
    ("s.gold += 5 + 2 * level;", "s.gold += (5 + 2 * level) * HuntMult;"),
    ('Fmt(300 * level) + " лома, " + Fmt(100 * level) + " топл., " + 30 * level + " опыта, " + (5 + 2 * level) + " зол.";',
     'Fmt(300 * level * HuntMult) + " лома, " + Fmt(100 * level * HuntMult) + " топл., " + 30 * level * HuntMult + " опыта, " + (5 + 2 * level) * HuntMult + " зол.";'),
    ("(1f - 0.08f * s.research[TechMedicine]));",
     "(1f - 0.08f * s.research[TechMedicine]) * DefenseMult);"),
])

WIDGETS = '''void BuildEventWidgets()
    {
        var t = tabs[TabBase];
        eventText = MakeText(t, "", 26, Fx.Amber);
        Put(eventText.rectTransform, BottomMid, BottomMid, new Vector2(0f, NavH + 370f), new Vector2(1000f, 80f));

        wheelButton = StellarButton.Create(t, font, "КОЛЕСО СИНГУЛЯРНОСТИ: КРУТИТЬ!");
        wheelButton.Tint = Fx.Amber;
        Put((RectTransform)wheelButton.transform, BottomMid, BottomMid, new Vector2(0f, NavH + 250f), new Vector2(760f, 100f));
        wheelButton.Clicked += () => WheelClicked?.Invoke();
    }

    void UpdateEvent(GameState s)
    {
        string bonus = (GameRules.LeviathanDay ? "Награды охоты x2  " : "") +
                       (GameRules.DefenseDay ? "Потери -50%  " : "") +
                       (GameRules.WheelDay ? (GameRules.WheelReady(s) ? "Колесо готово" : "Колесо использовано") : "");
        eventText.text = "СЕГОДНЯ: " + GameRules.EventToday + "\\n" + bonus;
        wheelButton.gameObject.SetActive(GameRules.WheelReady(s));
    }

    void BuildBuildingsTab()'''

patch('Hud.cs', [
    ("public event Action RecruitClicked;", "public event Action RecruitClicked, WheelClicked;"),
    ("    int tab;", "    int tab;\n    Text eventText;\n    StellarButton wheelButton;"),
    ("        BuildBaseTab();", "        BuildBaseTab();\n        BuildEventWidgets();"),
    ("void BuildBuildingsTab()", WIDGETS),
    ("// Здания", "UpdateEvent(s);\n\n        // Здания"),
])

WHEEL = '''void OnWheel()
    {
        string prize = GameRules.Spin(state);
        if (prize == null) return;
        Haptics.Tick(40);
        fx.Burst(reactor.transform.position, 25);
        hud.FloatText("КОЛЕСО: " + prize, Fx.Amber);
        SaveAndRefresh();
    }

    void SaveAndRefresh()'''

patch('GameBootstrap.cs', [
    ("hud.HuntClicked += OnHunt;", "hud.HuntClicked += OnHunt;\n        hud.WheelClicked += OnWheel;"),
    ("void SaveAndRefresh()", WHEEL),
])
