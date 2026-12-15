using UnityEngine;
using UnityEngine.EventSystems;

public class GameBootstrap : MonoBehaviour
{
    const float AutoSaveInterval = 10f;

    // Точки колонии: реактор, труба печи и крыша жилого блока. Здесь горят лампы и идёт пар
    static readonly Vector3[] Spots =
    {
        new Vector3(0f, 2.5f, 0f),
        ColonyCity.Pos(GameRules.Furnace) + new Vector3(-0.44f, 2.5f, 0.31f),
        ColonyCity.Pos(GameRules.Housing) + new Vector3(0f, 2.7f, 0f),
    };

    GameState state;
    readonly SurvivalState survival = new SurvivalState();
    ReactorCore reactor;
    ColonyCity city;
    SpaceParallax backdrop;
    BurstFx fx;
    BuildFx buildFx;
    CameraShake shake;
    MapCamera map;
    Hud hud;
    SurvivalView view;
    BreathVignette breath;
    SanityFx sanityFx;
    EnvLights lights;
    Atmosphere atmosphere;
    float incomeTimer, saveTimer, vignetteTimer;

    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.Portrait;
        state = SaveSystem.Load();
        GameRules.Normalize(state);

        // Изометрическая камера, высокий ракурс и солнце настраивает SceneRig
        var cam = Camera.main != null
            ? Camera.main
            : new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Fx.Hex(0x05070D);
        SceneRig.Setup(cam);
        if (cam.GetComponent<PhysicsRaycaster>() == null) cam.gameObject.AddComponent<PhysicsRaycaster>();
        shake = cam.gameObject.AddComponent<CameraShake>();

        // Карту можно двигать пальцем и приближать щипком
        map = cam.gameObject.AddComponent<MapCamera>();
        map.Init(cam, shake);

        // Фон строим по самому дальнему масштабу, чтобы при отдалении по краям не было пустоты
        cam.orthographicSize = MapCamera.MaxSize;
        backdrop = New<SpaceParallax>("Parallax");
        backdrop.Build(cam);
        cam.orthographicSize = MapCamera.DefaultSize;

        city = New<ColonyCity>("City");
        city.Build(cam);
        city.BuildingTapped += OnBuildingTapped;

        reactor = New<ReactorCore>("Reactor");
        reactor.transform.position = Spots[0];
        reactor.Build(cam);

        fx = New<BurstFx>("Fx");
        fx.Build(cam);
        buildFx = New<BuildFx>("BuildFx");
        buildFx.Build();

        // Свет и воздух: лампы у точек колонии и пар из вентиляции
        lights = EnvLights.Create(Spots);
        atmosphere = Atmosphere.Create(cam, Spots);

        hud = Hud.Create();
        hud.HuntLevel = state.monsterLevel;
        hud.UpgradeClicked += i =>
        {
            bool ok = GameRules.StartBuild(state, i);
            if (ok) Quests.Progress(state, Quests.Kind.Build);
            Apply(ok);
        };
        hud.ResearchClicked += i =>
        {
            bool ok = GameRules.StartResearch(state, i);
            if (ok) Quests.Progress(state, Quests.Kind.Research);
            Apply(ok);
        };
        hud.TrainClicked += type =>
        {
            int count = GameRules.MaxTrain(state, type);
            bool ok = GameRules.StartTrain(state, type, count);
            if (ok) Quests.Progress(state, Quests.Kind.Train, count);
            Apply(ok);
        };
        hud.SpeedUpClicked += q => Apply(GameRules.SpeedUp(state, q));
        hud.HeroActionClicked += OnHeroAction;
        hud.RecruitClicked += OnRecruit;
        hud.HuntClicked += OnHunt;
        hud.ExpeditionClicked += OnExpedition;
        hud.WheelClicked += OnWheel;
        hud.QuestClaimClicked += OnQuestClaim;
        map.DragStarted += hud.HideBuildingCard;

        // Панель выживания во вкладке «База» и дыхание экрана при нехватке воздуха
        var baseTab = hud.transform.Find("БАЗА");
        view = SurvivalView.Create(baseTab != null ? baseTab : hud.transform);
        breath = BreathVignette.Create((RectTransform)hud.transform);
        sanityFx = SanityFx.Create((RectTransform)hud.transform);

        // Тап по реактору чисто косметический
        reactor.Tapped += _ =>
        {
            if (MapCamera.SuppressTap) return;
            fx.Burst(reactor.transform.position, 8);
            Haptics.Tick();
            map.FocusOn(Vector3.zero);
            hud.ShowBuildingCard(GameRules.Reactor);
        };

        CatchUp();

        // Награда за вход ждёт: сразу показываем её, как ежедневное окно в других играх
        if (Quests.LoginReady(state)) hud.ShowQuests(Hud.QuestTabLogin);
    }

    static T New<T>(string name) where T : Component => new GameObject(name).AddComponent<T>();

    void Update()
    {
        int built = GameRules.TryCompleteBuild(state);
        if (built >= 0)
        {
            buildFx.PlayAt(built == GameRules.Reactor ? reactor.transform.position : city.PositionOf(built));
            Celebrate(GameRules.Names[built] + ": УР. " + GameRules.Level(state, built));
        }

        int trained = GameRules.TryCompleteTrain(state);
        if (trained > 0) Celebrate("ОБУЧЕНО СОЛДАТ: " + trained);

        int tech = GameRules.TryCompleteResearch(state);
        if (tech >= 0) Celebrate(GameRules.TechNames[tech] + ": УР. " + state.research[tech]);
        AdvanceStory();

        incomeTimer += Time.deltaTime;
        if (incomeTimer >= 1f)
        {
            incomeTimer -= 1f;
            int before = state.residents;
            GameRules.Tick(state, 1f);
            int lost = before - state.residents;
            if (lost > 0) WarnLoss(lost);
            Refresh();
        }

        saveTimer += Time.unscaledDeltaTime;
        if (saveTimer >= AutoSaveInterval)
        {
            saveTimer = 0f;
            SaveSystem.Save(state);
        }

        if (vignetteTimer > 0f)
        {
            vignetteTimer -= Time.deltaTime;
            if (vignetteTimer <= 0f) hud.Vignette.Active = false;
        }
    }

    // Доход, потери и восстановление за время, пока игры не было
    void CatchUp()
    {
        int before = state.residents;
        float gained = Offline.Catch(state);
        int lost = before - state.residents;
        Refresh();
        if (lost > 0) hud.FloatText("ЗА ВРЕМЯ ОТСУТСТВИЯ БЕЗ ВОЗДУХА ПОГИБЛО " + lost, Fx.Red);
        else if (gained >= 100f) hud.FloatText("ОФЛАЙН: +" + GameRules.Fmt(gained) + " ЛОМА", Fx.Amber);
    }

    // Тап по зданию: камера плавно подходит к нему, внизу открывается карточка с ценой и кнопкой
    void OnBuildingTapped(int index)
    {
        Haptics.Tick();
        map.FocusOn(city.PositionOf(index));
        hud.ShowBuildingCard(index);
    }

    void WarnLoss(int lost)
    {
        hud.FloatText("НЕТ ВОЗДУХА: ПОГИБЛО " + lost, Fx.Red);
        hud.Vignette.Active = true;
        vignetteTimer = 1.5f;
    }

    void Apply(bool ok)
    {
        if (!ok) return;
        Haptics.Tick();
        SaveAndRefresh();
    }

    void Celebrate(string text)
    {
        Vector3 pos = reactor.transform.position;
        reactor.Punch();
        fx.Shockwave(pos, Fx.Cyan);
        fx.Burst(pos, 30);
        shake.Shake();
        Haptics.Tick(40);
        hud.FloatText(text, Fx.Amber);
        SaveAndRefresh();
    }

    // Действия из окна героя: уровень, звезда, навык, снаряжение
    void OnHeroAction(int hero, int action)
    {
        if (hero < 0 || hero >= state.heroes.Count) return;
        string msg;
        bool ok;
        if (action == Hud.ActLevel)
        {
            ok = GameRules.LevelUpHero(state, hero);
            msg = "УРОВЕНЬ ГЕРОЯ +1";
        }
        else if (action == Hud.ActStar)
        {
            ok = GameRules.StarUp(state, hero);
            msg = "ЗВЕЗДА +1: " + state.heroes[hero].name;
        }
        else if (action >= Hud.ActGear)
        {
            int slot = action - Hud.ActGear;
            ok = GameRules.GearUp(state, hero, slot);
            msg = "СНАРЯЖЕНИЕ: " + GameRules.GearNames[slot] + " +1";
        }
        else
        {
            int k = action - Hud.ActSkill;
            ok = GameRules.SkillUp(state, hero, k);
            msg = "НАВЫК: " + GameRules.SkillNames[k] + " +1";
        }

        if (!ok) return;
        Quests.Progress(state, Quests.Kind.HeroUp);
        Haptics.Tick();
        hud.FloatText(msg, Fx.Amber);
        SaveAndRefresh();
    }

    // Игрок забрал награду в окне заданий
    void OnQuestClaim(int category, int index)
    {
        string msg = Quests.Claim(state, category, index);
        if (msg == null) return;
        Haptics.Tick(30);
        fx.Burst(reactor.transform.position, 12);
        hud.FloatText(msg, Fx.Amber);
        SaveAndRefresh();
    }

    void OnRecruit()
    {
        string msg = GameRules.Recruit(state);
        if (msg == null) return;
        Haptics.Tick(40);
        hud.FloatText(msg, Fx.Amber);
        SaveAndRefresh();
    }

    void OnWheel()
    {
        string prize = GameRules.Spin(state);
        if (prize == null) return;
        Haptics.Tick(40);
        fx.Burst(reactor.transform.position, 25);
        hud.FloatText("КОЛЕСО: " + prize, Fx.Amber);
        SaveAndRefresh();
    }

    void OnExpedition()
    {
        const float staminaCost = 20f;
        if (GameRules.Level(state, GameRules.Beacon) < 2 || state.stamina < staminaCost) return;

        state.stamina -= staminaCost;
        string report;

        switch (UnityEngine.Random.Range(0, 4))
        {
            case 0:
                int scrapFound = UnityEngine.Random.Range(500, 901);
                int fuelFound = UnityEngine.Random.Range(100, 201);
                int goldFound = UnityEngine.Random.Range(20, 41);
                state.scrap += scrapFound;
                state.fuel += fuelFound;
                state.gold += goldFound;
                report = "ОБНАРУЖЕНА ЗАБРОШЕННАЯ СТАНЦИЯ: +" +
                    scrapFound + " ЛОМА, +" + fuelFound + " ТОПЛИВА, +" + goldFound + " ЗОЛОТА";
                break;

            case 1:
                int dataXp = UnityEngine.Random.Range(150, 301);
                int dataGold = UnityEngine.Random.Range(40, 81);
                state.heroXp += dataXp;
                state.gold += dataGold;
                report = "СОБРАНЫ ДАННЫЕ: +" + dataXp + " ОПЫТА, +" + dataGold + " ЗОЛОТА";
                break;

            case 2:
                int salvage = UnityEngine.Random.Range(300, 601);
                int salvageFuel = UnityEngine.Random.Range(150, 301);
                state.scrap += salvage;
                state.fuel += salvageFuel;
                report = "НАЙДЕН ГРУЗОВОЙ КОНТЕЙНЕР: +" +
                    salvage + " ЛОМА, +" + salvageFuel + " ТОПЛИВА";
                break;

            default:
                int scanXp = UnityEngine.Random.Range(100, 201);
                int scanGold = UnityEngine.Random.Range(50, 101);
                state.heroXp += scanXp;
                state.gold += scanGold;
                report = "СИГНАЛ ИЗ ДАЛЬНЕГО СЕКТОРА: +" +
                    scanXp + " ОПЫТА, +" + scanGold + " ЗОЛОТА";
                break;
        }

        state.expeditionCount++;
        Quests.Progress(state, Quests.Kind.Expedition);
        if (state.expeditionCount % 5 == 0)
        {
            state.scrap += 300;
            state.gold += 100;
            report += "\nБОНУС ЗА 5 ЭКСПЕДИЦИЙ: +300 ЛОМА, +100 ЗОЛОТА";
        }

        // Редкий бонус экспедиции: осколок случайного героя.
        if (state.heroes != null && state.heroes.Count > 0 && UnityEngine.Random.value < 0.15f)
        {
            var hero = state.heroes[UnityEngine.Random.Range(0, state.heroes.Count)];
            hero.shards += GameRules.ShardDrop;
            report += "\nОСКОЛОК ГЕРОЯ: " + hero.name;
        }

        if (state.expeditionLog == null)
            state.expeditionLog = new System.Collections.Generic.List<string>();
        state.expeditionLog.Insert(0, "#" + state.expeditionCount + " · " + report);
        if (state.expeditionLog.Count > 5)
            state.expeditionLog.RemoveRange(5, state.expeditionLog.Count - 5);

        fx.Burst(reactor.transform.position, 30);
        Haptics.Tick(40);
        hud.FloatText(report, Fx.Amber);
        SaveAndRefresh();
    }

    void OnHunt(int level)
    {
        if (state.stamina < GameRules.HuntStamina) return;
        int unlocked = state.monsterLevel;
        bool win = GameRules.Hunt(state, level, out int dead, out int hurt, out string shardHero);
        Quests.Progress(state, Quests.Kind.Hunt);
        string losses = (dead > 0 ? " · ПОГИБЛО: " + dead : "") +
                        (hurt > 0 ? " · РАНЕНО: " + hurt : "") +
                        (shardHero != null ? " · ОСКОЛОК: " + shardHero : "");

        fx.Shockwave(reactor.transform.position, Fx.Red);
        if (win)
        {
            fx.Burst(reactor.transform.position, 20);
            shake.Shake(0.2f, 0.35f);
            Haptics.Tick(25);
            hud.FloatText("ПОБЕДА!" + losses, Fx.Amber);
            if (state.monsterLevel > unlocked) hud.HuntLevel = state.monsterLevel;
        }
        else
        {
            shake.Shake(0.35f, 0.5f);
            Haptics.Tick(80);
            hud.FloatText("ПОРАЖЕНИЕ" + losses, Fx.Red);
            hud.Vignette.Active = true;
            vignetteTimer = 1.5f;
        }
        SaveAndRefresh();
    }

    void AdvanceStory()
    {
        int previous = state.storyStep;
        while (state.storyStep < 5)
        {
            bool complete = state.storyStep == 0
                ? GameRules.Level(state, GameRules.Furnace) >= 1
                : state.storyStep == 1
                    ? state.reactorLevel >= 2
                    : state.storyStep == 2
                        ? GameRules.Level(state, GameRules.Housing) >= 1
                        : state.storyStep == 3
                            ? GameRules.Level(state, GameRules.Beacon) >= 1
                            : GameRules.Level(state, GameRules.Beacon) >= 2;
            if (!complete) break;
            state.storyStep++;
        }
        if (state.storyStep == previous) return;

        if (previous < 3 && state.storyStep >= 3)
        {
            state.gold += 100;
            state.scrap += 300;
            hud.FloatText("ГЛАВА I ЗАВЕРШЕНА: +100 ЗОЛОТА, +300 ЛОМА", Fx.Amber);
        }
        if (previous < 4 && state.storyStep >= 4)
        {
            state.gold += 150;
            state.scrap += 500;
            hud.FloatText("ГЛАВА II ЗАВЕРШЕНА: +150 ЗОЛОТА, +500 ЛОМА", Fx.Amber);
        }
        if (previous < 5 && state.storyStep >= 5)
        {
            state.gold += 250;
            state.scrap += 800;
            hud.FloatText("ГЛАВА III ЗАВЕРШЕНА: +250 ЗОЛОТА, +800 ЛОМА", Fx.Amber);
        }
        SaveAndRefresh();
    }

    void SaveAndRefresh()
    {
        SaveSystem.Save(state);
        Refresh();
    }

    // Все эффекты читают одну систему состояний
    void Refresh()
    {
        reactor.Level = state.reactorLevel;
        hud.SetState(state);

        survival.Refresh(state);
        var v = survival.Current;
        city.SetState(state);
        city.Power = v.Energy;
        view.Set(state, v);
        breath.Apply(v);
        sanityFx.Apply(v);
        lights.Apply(v);
        atmosphere.Apply(v);
        backdrop.Apply(v);
        DayCycle.ApplySun(SceneRig.SunLight);
        SceneRig.ApplyDayTint();
    }

    void OnApplicationPause(bool paused)
    {
        if (hud == null) return;
        if (paused) SaveSystem.Save(state);
        else CatchUp();
    }

    void OnApplicationQuit() => SaveSystem.Save(state);
}
