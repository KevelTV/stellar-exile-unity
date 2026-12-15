using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class Hud : MonoBehaviour
{
    // Коды действий в панели героя: уровень, звезда, навык (+k), снаряжение (+слот)
    public const int ActLevel = 0, ActStar = 1, ActSkill = 10, ActGear = 20;

    public event Action<int> UpgradeClicked, ResearchClicked, TrainClicked, SpeedUpClicked, HuntClicked;
    public event Action<int, int> HeroActionClicked;
    public event Action RecruitClicked, WheelClicked, ExpeditionClicked;
    public DangerVignette Vignette { get; private set; }
    public int HuntLevel { get; set; } = 1;

    class Row
    {
        public Text title, line1, line2;
        public StellarButton button;
    }

    const float TopH = 170f, NavH = 170f, RowH = 140f, RowStep = 150f;
    const int TabBase = 0, TabBuildings = 1, TabArmy = 2, TabTech = 3, TabHeroes = 4, TabHunt = 5;
    static readonly string[] TabNames = { "БАЗА", "ЗДАНИЯ", "АРМИЯ", "НАУКА", "ГЕРОИ", "ОХОТА" };
    static readonly Color Muted = Fx.Hex(0x78909C);
    static readonly Color Grey = Fx.Hex(0xB0BEC5);
    static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    static readonly Vector2 TopMid = new Vector2(0.5f, 1f);
    static readonly Vector2 TopRight = new Vector2(1f, 1f);
    static readonly Vector2 BottomMid = new Vector2(0.5f, 0f);
    static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
    static readonly Vector2 BottomRight = new Vector2(1f, 0f);

    readonly RectTransform[] tabs = new RectTransform[6];
    readonly StellarButton[] nav = new StellarButton[6];
    readonly List<Row> buildingRows = new List<Row>();
    readonly List<Row> armyRows = new List<Row>();
    readonly List<Row> techRows = new List<Row>();
    readonly List<Row> heroRows = new List<Row>();
    // Кнопки панели героя: уровень, звезда, навыки, снаряжение
    readonly StellarButton[] heroButtons = new StellarButton[2 + GameRules.SkillCount + GameRules.GearSlots];

    RectTransform root, heroList, heroPanel;
    Font font;
    Text govText, brText, resText, goldText, statusText, eventText, armyInfo, huntTitle, huntInfo;
    Text heroHeader, hpTitle, hpInfo, missionText, expeditionLogText;
    StellarButton baseButton, wheelButton, recruitButton, huntButton, prevButton, nextButton, expeditionButton;
    // Карточка здания: открывается тапом по зданию на карте
    RectTransform card, baseBottom;
    Text cardTitle, cardInfo, cardCost;
    StellarButton cardButton, cardClose;
    int cardIndex = -1;
    GameState state;
    ResourceFly resourceFly;
    bool hasResourceSnapshot;
    float lastScrap, lastFuel, lastHeroXp;
    int lastGold;
    int tab, openHero = -1;
    bool building, canBuild;

    public static Hud Create()
    {
        var go = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        var hud = go.AddComponent<Hud>();
        hud.Build();
        return hud;
    }

    void Build()
    {
        root = (RectTransform)transform;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        BuildBaseTab();
        BuildEventWidgets();
        BuildBuildingCard();
        BuildQuestPanel();
        BuildBuildingsTab();
        BuildArmyTab();
        BuildTechTab();
        BuildHeroesTab();
        BuildHeroPanel();
        BuildHuntTab();
        Vignette = DangerVignette.Create(root); // поверх вкладок, под панелями
        BuildTopBar();
        BuildNavBar();
        resourceFly = ResourceFly.Create(root);
        ShowTab(TabBase);
    }

    void BuildTopBar()
    {
        var bar = Band("TopBar", true, TopH);
        var right = new Vector2(1f, 1f);

        govText = MakeText(bar, "", 30, Color.white, TextAnchor.MiddleLeft);
        Put(govText.rectTransform, TopLeft, TopLeft, new Vector2(40f, -30f), new Vector2(500f, 50f));
        brText = MakeText(bar, "", 26, Fx.Cyan, TextAnchor.MiddleLeft);
        Put(brText.rectTransform, TopLeft, TopLeft, new Vector2(40f, -90f), new Vector2(500f, 44f));

        resText = MakeText(bar, "", 28, Grey, TextAnchor.MiddleRight);
        Put(resText.rectTransform, right, right, new Vector2(-40f, -30f), new Vector2(480f, 50f));
        goldText = MakeText(bar, "", 28, Fx.Hex(0xFFB300), TextAnchor.MiddleRight);
        Put(goldText.rectTransform, right, right, new Vector2(-40f, -90f), new Vector2(480f, 44f));
    }

    void BuildBaseTab()
    {
        // Без фона: карта видна насквозь, её можно двигать пальцем
        var t = MakeTab(TabBase, null);

        // Статус стройки или реактора: одна строка по центру под шапкой
        statusText = MakeText(t, "", 26, Grey);
        Put(statusText.rectTransform, TopMid, TopMid, new Vector2(0f, -TopH - 12f), new Vector2(1000f, 44f));

        // Нижняя группа: задание, событие и кнопка реактора. Прячется, пока открыта карточка здания
        baseBottom = Fx.UI("BaseBottom", t);
        Fx.Stretch(baseBottom);

        // Задание слева, как полоса квестов в Whiteout Survival
        var quest = Fx.UI("Quest", baseBottom);
        Put(quest, BottomLeft, BottomLeft, new Vector2(24f, NavH + 16f), new Vector2(660f, 96f));
        var questBg = quest.gameObject.AddComponent<Image>();
        questBg.color = new Color(0.03f, 0.06f, 0.11f, 0.65f);
        // Тап по полосе открывает окно заданий; красная точка в углу: есть награда
        quest.gameObject.AddComponent<Button>().onClick.AddListener(() => ShowQuests(QuestTabChapter));
        var dot = Fx.UI("Dot", quest);
        Put(dot, TopRight, TopRight, new Vector2(-8f, -8f), new Vector2(26f, 26f));
        questDot = dot.gameObject.AddComponent<Image>();
        questDot.color = Fx.Red;
        questDot.raycastTarget = false;
        questDot.gameObject.SetActive(false);
        missionText = MakeText(quest, "", 24, Fx.Amber, TextAnchor.MiddleLeft);
        missionText.horizontalOverflow = HorizontalWrapMode.Wrap;
        Fx.Stretch(missionText.rectTransform, 14f);

        // Одна кнопка справа: улучшить реактор, а во время стройки ускорить
        baseButton = StellarButton.Create(baseBottom, font, "");
        baseButton.Label.fontSize = 24;
        Put((RectTransform)baseButton.transform, BottomRight, BottomRight, new Vector2(-24f, NavH + 16f), new Vector2(340f, 96f));
        baseButton.Clicked += () =>
        {
            if (building) SpeedUpClicked?.Invoke(GameRules.QBuild);
            else UpgradeClicked?.Invoke(GameRules.Reactor);
        };
    }

    void BuildEventWidgets()
    {
        eventText = MakeText(baseBottom, "", 22, Fx.Amber, TextAnchor.MiddleLeft);
        Put(eventText.rectTransform, BottomLeft, BottomLeft, new Vector2(24f, NavH + 120f), new Vector2(660f, 64f));

        wheelButton = StellarButton.Create(baseBottom, font, "КОЛЕСО: КРУТИТЬ!");
        wheelButton.Tint = Fx.Amber;
        wheelButton.Label.fontSize = 24;
        Put((RectTransform)wheelButton.transform, BottomRight, BottomRight, new Vector2(-24f, NavH + 124f), new Vector2(340f, 90f));
        wheelButton.Clicked += () => WheelClicked?.Invoke();
    }

    // Карточка здания над нижней панелью: название, эффект, цена и кнопка
    void BuildBuildingCard()
    {
        card = Fx.UI("BuildingCard", tabs[TabBase]);
        Put(card, BottomMid, BottomMid, new Vector2(0f, NavH + 16f), new Vector2(1000f, 330f));
        var bg = card.gameObject.AddComponent<Image>();
        bg.color = new Color(0.04f, 0.08f, 0.14f, 0.94f);
        var line = card.gameObject.AddComponent<Outline>();
        line.effectColor = new Color(Fx.Cyan.r, Fx.Cyan.g, Fx.Cyan.b, 0.6f);
        line.effectDistance = new Vector2(3f, -3f);

        cardTitle = MakeText(card, "", 40, Color.white, TextAnchor.MiddleLeft);
        Put(cardTitle.rectTransform, TopLeft, TopLeft, new Vector2(28f, -18f), new Vector2(800f, 56f));
        cardInfo = MakeText(card, "", 26, Grey, TextAnchor.MiddleLeft);
        Put(cardInfo.rectTransform, TopLeft, TopLeft, new Vector2(28f, -82f), new Vector2(940f, 44f));
        cardCost = MakeText(card, "", 26, Fx.Amber, TextAnchor.MiddleLeft);
        Put(cardCost.rectTransform, TopLeft, TopLeft, new Vector2(28f, -128f), new Vector2(940f, 44f));

        cardButton = StellarButton.Create(card, font, "");
        Put((RectTransform)cardButton.transform, BottomMid, BottomMid, new Vector2(0f, 24f), new Vector2(920f, 100f));
        cardButton.Clicked += () =>
        {
            if (cardIndex < 0 || state == null) return;
            if (state.buildIndex == cardIndex) SpeedUpClicked?.Invoke(GameRules.QBuild);
            else UpgradeClicked?.Invoke(cardIndex);
        };

        cardClose = StellarButton.Create(card, font, "X");
        cardClose.Tint = Muted;
        Put((RectTransform)cardClose.transform, TopRight, TopRight, new Vector2(-16f, -16f), new Vector2(72f, 72f));
        cardClose.Clicked += HideBuildingCard;

        card.gameObject.SetActive(false);
    }

    // Показать карточку здания (0 — реактор). Нижняя группа кнопок на это время прячется
    public void ShowBuildingCard(int index)
    {
        if (state == null || tab != TabBase) return;
        cardIndex = index;
        card.gameObject.SetActive(true);
        baseBottom.gameObject.SetActive(false);
        RefreshCard();
    }

    public void HideBuildingCard()
    {
        if (cardIndex < 0) return;
        cardIndex = -1;
        card.gameObject.SetActive(false);
        baseBottom.gameObject.SetActive(true);
    }

    void RefreshCard()
    {
        var s = state;
        int i = cardIndex;
        int level = GameRules.Level(s, i);
        cardTitle.text = GameRules.Names[i] + "  УР. " + level;
        cardInfo.text = GameRules.Effect(s, i);

        if (s.buildIndex == i)
        {
            int cost = GameRules.SpeedUpCost(s, GameRules.QBuild);
            cardCost.text = "Строится · осталось " + GameRules.Clock(GameRules.SecondsLeft(s, GameRules.QBuild));
            cardButton.Label.text = "УСКОРИТЬ: " + cost + " ЗОЛ.";
            cardButton.Interactable = s.gold >= cost;
            cardButton.Pulse = false;
            return;
        }

        string why = GameRules.BlockReason(s, i);
        cardCost.text = level >= GameRules.MaxLevel ? "Максимальный уровень" : "Цена: " + BuildCost(s, i);
        cardButton.Label.text = why ?? (level == 0 ? "ПОСТРОИТЬ" : "УЛУЧШИТЬ");
        cardButton.Interactable = why == null;
        cardButton.Pulse = why == null;
    }

    void UpdateEvent(GameState s)
    {
        string bonus = (GameRules.LeviathanDay ? "Награды охоты x2  " : "") +
                       (GameRules.DefenseDay ? "Потери -50%  " : "") +
                       (GameRules.WheelDay ? (GameRules.WheelReady(s) ? "Колесо готово" : "Колесо использовано") : "");
        eventText.text = "СЕГОДНЯ: " + GameRules.EventToday + "\n" + bonus;
        wheelButton.gameObject.SetActive(GameRules.WheelReady(s));
    }

    void BuildBuildingsTab()
    {
        var list = MakeList(MakeTab(TabBuildings, "ЗДАНИЯ"));
        for (int i = 0; i < GameRules.BuildingCount; i++)
        {
            int index = i;
            buildingRows.Add(MakeRow(list, i, () =>
            {
                if (state != null && state.buildIndex == index) SpeedUpClicked?.Invoke(GameRules.QBuild);
                else UpgradeClicked?.Invoke(index);
            }));
        }
    }

    void BuildArmyTab()
    {
        var t = MakeTab(TabArmy, "АРМИЯ");

        armyInfo = MakeText(t, "", 28, Grey, TextAnchor.UpperCenter);
        Put(armyInfo.rectTransform, TopMid, TopMid, new Vector2(0f, -150f), new Vector2(1000f, 260f));

        var list = MakeList(t, 430f);
        for (int i = 0; i < GameRules.TroopTypes; i++)
        {
            int type = i;
            armyRows.Add(MakeRow(list, i, () =>
            {
                if (state == null) return;
                // Строка обучающегося типа ускоряет обучение, остальные — запускают его
                if (state.trainCount > 0 && state.trainType == type) SpeedUpClicked?.Invoke(GameRules.QTrain);
                else TrainClicked?.Invoke(type);
            }));
        }
    }

    void BuildTechTab()
    {
        var list = MakeList(MakeTab(TabTech, "ИССЛЕДОВАНИЯ"));
        for (int i = 0; i < GameRules.TechCount; i++)
        {
            int index = i;
            techRows.Add(MakeRow(list, i, () =>
            {
                if (state != null && state.researchIndex == index) SpeedUpClicked?.Invoke(GameRules.QResearch);
                else ResearchClicked?.Invoke(index);
            }));
        }
    }

    void BuildHeroesTab()
    {
        var t = MakeTab(TabHeroes, "СПЕЦИАЛИСТЫ");

        heroHeader = MakeText(t, "", 26, Grey, TextAnchor.MiddleLeft);
        Put(heroHeader.rectTransform, TopLeft, TopLeft, new Vector2(40f, -100f), new Vector2(1000f, 40f));

        heroList = MakeList(t, 160f);

        recruitButton = StellarButton.Create(t, font, "");
        recruitButton.Tint = Fx.Amber;
        Put((RectTransform)recruitButton.transform, BottomMid, BottomMid, new Vector2(0f, 30f), new Vector2(760f, 110f));
        recruitButton.Clicked += () => RecruitClicked?.Invoke();
    }

    // Окно героя поверх вкладки «Герои»: звёзды, навыки, снаряжение
    void BuildHeroPanel()
    {
        heroPanel = Fx.UI("HeroPanel", root);
        Fx.Stretch(heroPanel);
        heroPanel.offsetMin = new Vector2(0f, NavH);
        heroPanel.offsetMax = new Vector2(0f, -TopH);
        heroPanel.gameObject.AddComponent<Image>().color = new Color(Fx.Panel.r, Fx.Panel.g, Fx.Panel.b, 0.97f);

        hpTitle = MakeText(heroPanel, "", 44, Color.white, TextAnchor.MiddleLeft);
        Put(hpTitle.rectTransform, TopLeft, TopLeft, new Vector2(40f, -30f), new Vector2(760f, 60f));

        var close = StellarButton.Create(heroPanel, font, "ЗАКРЫТЬ");
        Put((RectTransform)close.transform, TopRight, TopRight, new Vector2(-40f, -30f), new Vector2(220f, 80f));
        close.Clicked += CloseHeroPanel;

        hpInfo = MakeText(heroPanel, "", 28, Grey, TextAnchor.UpperLeft);
        Put(hpInfo.rectTransform, TopMid, TopMid, new Vector2(0f, -110f), new Vector2(980f, 360f));

        for (int i = 0; i < heroButtons.Length; i++)
        {
            int act = i == 0 ? ActLevel
                : i == 1 ? ActStar
                : i < 2 + GameRules.SkillCount ? ActSkill + (i - 2)
                : ActGear + (i - 2 - GameRules.SkillCount);

            var b = StellarButton.Create(heroPanel, font, "");
            heroButtons[i] = b;
            Put((RectTransform)b.transform, TopMid, TopMid, new Vector2(0f, -500f - i * 115f), new Vector2(760f, 100f));
            b.Clicked += () => HeroActionClicked?.Invoke(openHero, act);
        }
        heroPanel.gameObject.SetActive(false);
    }

    void OpenHero(int index)
    {
        openHero = index;
        heroPanel.gameObject.SetActive(true);
        if (state != null) SetState(state);
    }

    void CloseHeroPanel()
    {
        openHero = -1;
        if (heroPanel != null) heroPanel.gameObject.SetActive(false);
    }

    void BuildHuntTab()
    {
        var t = MakeTab(TabHunt, "ОХОТА НА ТВАРЕЙ ПУСТОТЫ");

        huntTitle = MakeText(t, "", 56, Fx.Red);
        Put(huntTitle.rectTransform, TopMid, TopMid, new Vector2(0f, -160f), new Vector2(500f, 80f));

        prevButton = StellarButton.Create(t, font, "<");
        Put((RectTransform)prevButton.transform, TopMid, TopMid, new Vector2(-330f, -150f), new Vector2(120f, 100f));
        prevButton.Clicked += () => StepHunt(-1);

        nextButton = StellarButton.Create(t, font, ">");
        Put((RectTransform)nextButton.transform, TopMid, TopMid, new Vector2(330f, -150f), new Vector2(120f, 100f));
        nextButton.Clicked += () => StepHunt(1);

        huntInfo = MakeText(t, "", 30, Grey, TextAnchor.UpperCenter);
        Put(huntInfo.rectTransform, TopMid, TopMid, new Vector2(0f, -275f), new Vector2(1000f, 330f));
        expeditionLogText = MakeText(t, "", 18, Grey, TextAnchor.UpperLeft);
        Put(expeditionLogText.rectTransform, TopMid, TopMid, new Vector2(0f, -620f), new Vector2(1000f, 145f));

        huntButton = StellarButton.Create(t, font, "");
        huntButton.Tint = Fx.Red;
        Put((RectTransform)huntButton.transform, TopMid, TopMid, new Vector2(0f, -780f), new Vector2(760f, 120f));
        huntButton.Clicked += () => HuntClicked?.Invoke(HuntLevel);

        expeditionButton = StellarButton.Create(t, font, "");
        expeditionButton.Tint = Fx.Cyan;
        Put((RectTransform)expeditionButton.transform, TopMid, TopMid, new Vector2(0f, -920f), new Vector2(760f, 100f));
        expeditionButton.Clicked += () => ExpeditionClicked?.Invoke();
    }

    void BuildNavBar()
    {
        var bar = Band("NavBar", false, NavH);
        var mid = new Vector2(0.5f, 0.5f);
        for (int i = 0; i < nav.Length; i++)
        {
            int index = i;
            nav[i] = StellarButton.Create(bar, font, TabNames[i]);
            nav[i].Label.fontSize = 24;
            Put((RectTransform)nav[i].transform, new Vector2((i + 0.5f) / nav.Length, 0.5f), mid, Vector2.zero, new Vector2(164f, 110f));
            nav[i].Clicked += () => ShowTab(index);
        }
    }

    void StepHunt(int delta)
    {
        if (state == null) return;
        HuntLevel += delta;
        SetState(state);
    }

    void ShowTab(int index)
    {
        if (index != TabBase) HideBuildingCard();
        HideQuests();
        CloseHeroPanel();
        tab = index;
        for (int i = 0; i < tabs.Length; i++) tabs[i].gameObject.SetActive(i == tab);
        RefreshNav();
    }

    void RefreshNav()
    {
        for (int i = 0; i < nav.Length; i++) nav[i].Tint = i == tab ? Fx.Cyan : Muted;
        // Точка-уведомление, когда можно что-то строить
        nav[TabBuildings].Label.text = canBuild ? "ЗДАНИЯ •" : "ЗДАНИЯ";
    }

    public void SetState(GameState s)
    {
        if (hasResourceSnapshot)
        {
            if (s.scrap > lastScrap)
                PlayResourceFly("+" + GameRules.Fmt(s.scrap - lastScrap) + " ЛОМА", Fx.Amber, resText.rectTransform);
            if (s.fuel > lastFuel)
                PlayResourceFly("+" + GameRules.Fmt(s.fuel - lastFuel) + " ТОПЛИВА", Fx.Cyan, resText.rectTransform);
            if (s.gold > lastGold)
                PlayResourceFly("+" + (s.gold - lastGold) + " ЗОЛОТА", Fx.Hex(0xFFB300), goldText.rectTransform);
            if (s.heroXp > lastHeroXp)
                PlayResourceFly("+" + GameRules.Fmt(s.heroXp - lastHeroXp) + " ОПЫТА", Fx.Cyan, goldText.rectTransform);
        }

        lastScrap = s.scrap;
        lastFuel = s.fuel;
        lastGold = s.gold;
        lastHeroXp = s.heroXp;
        hasResourceSnapshot = true;

        state = s;
        building = s.buildIndex >= 0;

        // Шапка
        govText.text = "ГУБЕРНАТОР УР. " + s.govLevel;
        brText.text = "БР " + GameRules.Fmt(s.battleRating) + " · ОПЫТ " + s.govXp + "/" + GameRules.GovXpNeed(s);
        resText.text = "ЛОМ " + GameRules.Fmt(s.scrap) + "   ТОПЛИВО " + GameRules.Fmt(s.fuel);
        goldText.text = "ЗОЛОТО " + s.gold + "   ОПЫТ " + GameRules.Fmt(s.heroXp);

        // База
        missionText.text = s.storyStep switch
        {
            0 => "ГЛАВА I · ПАДЕНИЕ\nПострой печь — колония замерзает",
            1 => "ГЛАВА I · ПАДЕНИЕ\nПодними реактор до ур. 2",
            2 => "ГЛАВА I · ПАДЕНИЕ\nПострой жилой блок для выживших",
            3 => "ГЛАВА II · СИГНАЛ\nПострой сигнальный маяк",
            4 => "ГЛАВА III · ПОМЕХИ\nУлучши маяк до ур. 2",
            _ => "ГЛАВА III · ДАЛЬНИЙ СЕКТОР\nСигнал принят. Новые координаты получены",
        };
        if (building)
        {
            int cost = GameRules.SpeedUpCost(s, GameRules.QBuild);
            statusText.text = "Строится: " + GameRules.Names[s.buildIndex] + " · " +
                              GameRules.Clock(GameRules.SecondsLeft(s, GameRules.QBuild));
            baseButton.Label.text = "УСКОРИТЬ: " + cost + " ЗОЛ.";
            baseButton.Interactable = s.gold >= cost;
            baseButton.Pulse = false;
        }
        else
        {
            string why = GameRules.BlockReason(s, GameRules.Reactor);
            statusText.text = s.reactorLevel >= GameRules.MaxLevel
                ? "Реактор на максимуме"
                : "Реактор → ур. " + (s.reactorLevel + 1) + ": " + BuildCost(s, GameRules.Reactor);
            baseButton.Label.text = why ?? "УЛУЧШИТЬ РЕАКТОР";
            baseButton.Interactable = why == null;
            baseButton.Pulse = why == null;
        }

        UpdateEvent(s);
        if (cardIndex >= 0) RefreshCard();
        UpdateQuestWidgets(s);

        // Здания
        canBuild = false;
        for (int i = 0; i < buildingRows.Count; i++)
        {
            var r = buildingRows[i];
            int level = GameRules.Level(s, i);
            string why = GameRules.BlockReason(s, i);
            if (why == null) canBuild = true;

            r.title.text = GameRules.Names[i] + "  УР. " + level;
            r.line1.text = GameRules.Effect(s, i);
            r.line2.text = level >= GameRules.MaxLevel ? "" : "Цена: " + BuildCost(s, i);
            QueueButton(r, s, GameRules.QBuild, s.buildIndex == i, why, level == 0 ? "ПОСТРОИТЬ" : "УЛУЧШИТЬ");
        }

        // Армия
        int cap = GameRules.TroopCap(s);
        if (cap == 0)
        {
            armyInfo.text = "Построй казарму во вкладке «Здания», чтобы обучать солдат";
        }
        else
        {
            int lazaret = GameRules.Level(s, GameRules.Infirmary);
            string medic = lazaret == 0
                ? "Лазарет не построен: потери безвозвратны"
                : "Лазарет ур. " + lazaret + ": лечит " + GameRules.HealPerMin(s) + "/мин · раненых " +
                  GameRules.WoundedTotal(s) + " / " + GameRules.WoundedCap(s);
            armyInfo.text = "Солдаты: " + GameRules.TotalTroops(s) + " / " + cap +
                            " · сила " + GameRules.Fmt(GameRules.TroopPower(s)) +
                            "\n" + medic +
                            "\nПотери: " + GameRules.LossPercent(s, true) + "% при победе, " +
                            GameRules.LossPercent(s, false) + "% при поражении";
        }
        for (int i = 0; i < armyRows.Count; i++)
        {
            var r = armyRows[i];
            int have = s.troopCounts[i];
            int hurt = s.woundedCounts[i];
            r.title.text = GameRules.TroopNames[i] + "  ·  " + have + (hurt > 0 ? "  (ранено " + hurt + ")" : "");
            r.line1.text = "Сила " + GameRules.TroopPowerEach(i) + " · " + GameRules.TroopScrap(i) +
                           " лома + " + GameRules.TroopFuel(i) + " топл. · " + GameRules.TroopSpeed(i) + " с";

            if (s.trainCount > 0 && s.trainType == i)
            {
                int cost = GameRules.SpeedUpCost(s, GameRules.QTrain);
                r.line2.text = "Обучается " + s.trainCount + " · " + GameRules.Clock(GameRules.SecondsLeft(s, GameRules.QTrain));
                r.button.Label.text = "УСКОРИТЬ: " + cost + " ЗОЛ.";
                r.button.Interactable = s.gold >= cost;
            }
            else if (s.trainCount > 0)
            {
                r.line2.text = "Занято: идёт обучение другого типа";
                r.button.Label.text = "ЗАНЯТО";
                r.button.Interactable = false;
            }
            else
            {
                int max = GameRules.MaxTrain(s, i);
                r.line2.text = max > 0 ? "Можно обучить: " + max : "Нет места или ресурсов";
                r.button.Label.text = max > 0 ? "ОБУЧИТЬ " + max : "НЕТ";
                r.button.Interactable = max > 0;
            }
        }

        // Наука
        for (int i = 0; i < techRows.Count; i++)
        {
            var r = techRows[i];
            int level = s.research[i];
            r.title.text = GameRules.TechNames[i] + "  УР. " + level;
            r.line1.text = GameRules.TechEffect(s, i);
            r.line2.text = level >= GameRules.MaxTech
                ? ""
                : "Цена: " + Cost(GameRules.TechScrap(s, i), GameRules.TechFuel(s, i), GameRules.TechSeconds(s, i));
            QueueButton(r, s, GameRules.QResearch, s.researchIndex == i, GameRules.TechBlock(s, i), "ИССЛЕДОВАТЬ");
        }

        // Герои
        while (heroRows.Count < s.heroes.Count)
        {
            int index = heroRows.Count;
            heroRows.Add(MakeRow(heroList, index, () => OpenHero(index)));
        }
        heroHeader.text = "НАНЯТО " + s.heroes.Count + " / " + GameRules.MaxHeroes + " · повторный герой даёт осколки";
        for (int i = 0; i < s.heroes.Count; i++)
        {
            var h = s.heroes[i];
            var r = heroRows[i];
            bool maxStars = h.stars >= GameRules.MaxStars;

            r.title.text = h.name + "  ·  ЗВЁЗДЫ " + h.stars + "/" + GameRules.MaxStars;
            r.line1.text = h.rarity + " · ур. " + h.level + "/" + GameRules.HeroCap(s) +
                           " · сила " + GameRules.Fmt(GameRules.HeroPower(h));
            r.line2.text = maxStars ? "Звёзды максимальны" : "Осколки " + h.shards + "/" + GameRules.StarShards(h);
            SetBtn(r.button, "ОТКРЫТЬ", true);
        }
        recruitButton.Label.text = "ПРИЗЫВ ГЕРОЯ: " + GameRules.RecruitGold + " ЗОЛ.";
        recruitButton.Interactable =
            s.gold >= GameRules.RecruitGold &&
            s.heroes.Count < GameRules.MaxHeroes;

        // Охота
        HuntLevel = Mathf.Clamp(HuntLevel, 1, s.monsterLevel);
        int chance = Mathf.RoundToInt(GameRules.WinChance(s, HuntLevel) * 100f);
        bool hasStamina = s.stamina >= GameRules.HuntStamina;
        huntTitle.text = "ТВАРЬ УР. " + HuntLevel;
        huntInfo.text =
            "Сила врага: " + GameRules.Fmt(GameRules.MonsterPower(HuntLevel)) +
            "\nСила отряда: " + GameRules.Fmt(GameRules.SquadPower(s)) +
            "\nШанс победы: " + chance + "%" +
            "\n\nНаграда: " + GameRules.RewardText(HuntLevel) +
            "\n\nСолдаты: " + GameRules.TotalTroops(s) + " (потери " + GameRules.LossPercent(s, true) + "% / " +
            GameRules.LossPercent(s, false) + "%)" +
            "\nВыносливость: " + Mathf.FloorToInt(s.stamina) + "/" + GameRules.MaxStamina +
            " (охота: " + GameRules.HuntStamina + ")";
        prevButton.Interactable = HuntLevel > 1;
        nextButton.Interactable = HuntLevel < s.monsterLevel;
        huntButton.Label.text = hasStamina ? "ОХОТИТЬСЯ" : "НЕТ ВЫНОСЛИВОСТИ";
        huntButton.Interactable = hasStamina;
        bool expeditionOpen = GameRules.Level(s, GameRules.Beacon) >= 2;
        bool expeditionReady = s.stamina >= 20f;
        expeditionButton.Label.text = !expeditionOpen ? "ЭКСПЕДИЦИЯ: НУЖЕН МАЯК УР. 2"
            : !expeditionReady ? "ЭКСПЕДИЦИЯ: НУЖНО 20 ВЫНОСЛИВОСТИ"
            : "ВЫЛЕТ · 20 ВЫН. · " + (5 - s.expeditionCount % 5) + " ДО БОНУСА";
        expeditionButton.Interactable = expeditionOpen && expeditionReady;

        expeditionLogText.text = "ЖУРНАЛ ЭКСПЕДИЦИЙ";
        if (s.expeditionLog != null)
        {
            int shown = Mathf.Min(3, s.expeditionLog.Count);
            for (int i = 0; i < shown; i++)
                expeditionLogText.text += "\\n" + s.expeditionLog[i];
        }
        if (s.expeditionLog == null || s.expeditionLog.Count == 0)
            expeditionLogText.text += "\\nЗаписей пока нет";

        // Окно героя, если открыто
        if (openHero >= 0)
        {
            if (openHero < s.heroes.Count) RefreshHeroPanel(s);
            else CloseHeroPanel();
        }

        RefreshNav();
    }

    void RefreshHeroPanel(GameState s)
    {
        var h = s.heroes[openHero];
        int cap = GameRules.HeroCap(s);

        hpTitle.text = h.name;
        hpInfo.text =
            h.rarity + " · ур. " + h.level + "/" + cap + " · сила " + GameRules.Fmt(GameRules.HeroPower(h)) +
            "\nЗвёзды " + h.stars + "/" + GameRules.MaxStars + " · лимит реактора: " + GameRules.StarCap(s) +
            " · осколки " + h.shards +
            "\n" + GameRules.SkillEffect(h, 0) +
            "\n" + GameRules.SkillEffect(h, 1) +
            "\nСнаряжение: +5% силы за уровень каждого слота (лимит слота: " + GameRules.GearCap(h) + ")";

        // Уровень героя (опыт)
        int lcost = GameRules.HeroCost(h);
        bool lcap = h.level >= cap;
        bool lenough = s.heroXp >= lcost;
        SetBtn(heroButtons[0],
            lcap ? "ЛИМИТ: УЛУЧШИ РЕАКТОР"
            : lenough ? "ПОВЫСИТЬ УР.: " + GameRules.Fmt(lcost) + " ОПЫТА"
            : "НУЖНО ОПЫТА: " + GameRules.Fmt(lcost),
            !lcap && lenough);

        // Звезда (осколки)
        int scost = GameRules.StarShards(h);
        bool starMax = h.stars >= GameRules.MaxStars;
        bool starLimit = !starMax && h.stars >= GameRules.StarCap(s);
        if (starMax) SetBtn(heroButtons[1], "ЗВЁЗДЫ МАКСИМУМ", false);
        else if (starLimit) SetBtn(heroButtons[1], "ЛИМИТ: УЛУЧШИ РЕАКТОР", false);
        else SetBtn(heroButtons[1], "ЗВЕЗДА " + (h.stars + 1) + ": " + scost + " ОСКОЛКОВ", h.shards >= scost);

        // Навыки (золото, потолок = звёзды)
        for (int k = 0; k < GameRules.SkillCount; k++)
        {
            int lv = h.skills[k];
            int sc = GameRules.SkillGold(h, k);
            bool lim = lv >= h.stars;
            SetBtn(heroButtons[2 + k],
                lim ? GameRules.SkillNames[k] + ": ЛИМИТ ЗВЁЗД"
                : GameRules.SkillNames[k] + " ур. " + (lv + 1) + ": " + sc + " ЗОЛ.",
                !lim && s.gold >= sc);
        }

        // Снаряжение (лом и топливо, потолок = звёзды × 2)
        for (int g = 0; g < GameRules.GearSlots; g++)
        {
            int lv = h.gear[g];
            bool lim = lv >= GameRules.GearCap(h);
            int sc = GameRules.GearScrap(lv);
            int fc = GameRules.GearFuel(lv);
            SetBtn(heroButtons[2 + GameRules.SkillCount + g],
                lim ? GameRules.GearNames[g] + ": ЛИМИТ ЗВЁЗД"
                : GameRules.GearNames[g] + " ур. " + (lv + 1) + ": " + GameRules.Fmt(sc) + " ЛОМА · " + GameRules.Fmt(fc) + " ТОПЛ.",
                !lim && s.scrap >= sc && s.fuel >= fc);
        }
    }

    static void SetBtn(StellarButton b, string text, bool on)
    {
        b.Label.text = text;
        b.Interactable = on;
    }

    // Кнопка строки: запуск, а если строка сейчас в работе — ускорение за золото
    static void QueueButton(Row r, GameState s, int queue, bool mine, string why, string action)
    {
        if (mine)
        {
            int cost = GameRules.SpeedUpCost(s, queue);
            r.line2.text = "Нажми на таймер, чтобы ускорить";
            r.button.Label.text = GameRules.Clock(GameRules.SecondsLeft(s, queue)) + " · " + cost + " ЗОЛ.";
            r.button.Interactable = s.gold >= cost;
        }
        else
        {
            r.button.Label.text = why ?? action;
            r.button.Interactable = why == null;
        }
    }

    static string BuildCost(GameState s, int i) =>
        Cost(GameRules.ScrapCost(s, i), GameRules.FuelCost(s, i), GameRules.BuildSeconds(s, i));

    static string Cost(int scrap, int fuel, int seconds) =>
        GameRules.Fmt(scrap) + " лома" + (fuel > 0 ? " + " + GameRules.Fmt(fuel) + " топл." : "") +
        " · " + GameRules.Clock(seconds);

    void PlayResourceFly(string label, Color color, RectTransform target)
    {
        if (resourceFly == null || target == null) return;

        Vector2 end;
        Vector2 start;
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(null, target.position);
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screen, null, out end))
            return;

        // Подпись шириной ~420: центр держим подальше от краёв, чтобы не обрезалась
        float limit = Mathf.Max(0f, root.rect.width * 0.5f - 230f);
        end.x = Mathf.Clamp(end.x, -limit, limit);
        start = end + Vector2.down * 90f;
        resourceFly.Play(label, color, start, end);
    }

    public void FloatText(string s, Color c) => StartCoroutine(FloatRoutine(s, c));

    IEnumerator FloatRoutine(string s, Color c)
    {
        // Длинная подпись переносится на вторую строку и не вылезает за экран
        var t = MakeText(root, s, 42, c);
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.rectTransform.sizeDelta = new Vector2(Mathf.Min(900f, root.rect.width - 60f), 140f);
        var outline = t.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(2f, -2f);

        var start = new Vector2(0f, 100f);
        for (float k = 0f; k < 1f; k += Time.deltaTime / 1.4f)
        {
            float eased = 1f - (1f - k) * (1f - k);
            t.rectTransform.anchoredPosition = start + Vector2.up * 180f * eased;
            t.color = new Color(c.r, c.g, c.b, 1f - k);
            yield return null;
        }
        Destroy(t.gameObject);
    }

    // --- помощники ---

    RectTransform MakeTab(int index, string title)
    {
        var rt = Fx.UI(TabNames[index], root);
        Fx.Stretch(rt);
        tabs[index] = rt;
        if (index == TabBase) return rt;

        rt.offsetMin = new Vector2(0f, NavH);
        rt.offsetMax = new Vector2(0f, -TopH);
        rt.gameObject.AddComponent<Image>().color = new Color(Fx.Panel.r, Fx.Panel.g, Fx.Panel.b, 0.92f);
        var t = MakeText(rt, title, 44, Color.white, TextAnchor.MiddleLeft);
        Put(t.rectTransform, TopLeft, TopLeft, new Vector2(40f, -30f), new Vector2(900f, 60f));
        return rt;
    }

    RectTransform MakeList(RectTransform parent, float topOffset = 120f)
    {
        var list = Fx.UI("List", parent);
        Fx.Stretch(list);
        list.offsetMax = new Vector2(0f, -topOffset);
        return list;
    }

    Row MakeRow(RectTransform list, int index, Action onClick)
    {
        var rt = Fx.UI("Row", list);
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -index * RowStep);
        rt.sizeDelta = new Vector2(-80f, RowH);
        rt.gameObject.AddComponent<Image>().color = Fx.Hex(0x1E2A3A);

        var r = new Row();
        r.title = MakeText(rt, "", 34, Color.white, TextAnchor.MiddleLeft);
        Put(r.title.rectTransform, TopLeft, TopLeft, new Vector2(30f, -8f), new Vector2(640f, 44f));
        r.line1 = MakeText(rt, "", 24, Grey, TextAnchor.MiddleLeft);
        Put(r.line1.rectTransform, TopLeft, TopLeft, new Vector2(30f, -56f), new Vector2(640f, 34f));
        r.line2 = MakeText(rt, "", 24, Fx.Amber, TextAnchor.MiddleLeft);
        Put(r.line2.rectTransform, TopLeft, TopLeft, new Vector2(30f, -94f), new Vector2(640f, 34f));

        r.button = StellarButton.Create(rt, font, "");
        r.button.Label.fontSize = 24;
        var side = new Vector2(1f, 0.5f);
        Put((RectTransform)r.button.transform, side, side, new Vector2(-20f, 0f), new Vector2(300f, 100f));
        r.button.Clicked += onClick;
        return r;
    }

    RectTransform Band(string name, bool top, float height)
    {
        var rt = Fx.UI(name, root);
        float y = top ? 1f : 0f;
        rt.anchorMin = new Vector2(0f, y);
        rt.anchorMax = new Vector2(1f, y);
        rt.pivot = new Vector2(0.5f, y);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, height);
        rt.gameObject.AddComponent<Image>().color = new Color(Fx.Panel.r, Fx.Panel.g, Fx.Panel.b, 0.85f);
        return rt;
    }

    Text MakeText(Transform parent, string s, int size, Color c, TextAnchor align = TextAnchor.MiddleCenter)
    {
        var t = Fx.UI("Text", parent).gameObject.AddComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.color = c;
        t.text = s;
        t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    static void Put(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }
}
