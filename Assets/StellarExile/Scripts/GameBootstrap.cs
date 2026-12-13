using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    const float AutoSaveInterval = 10f;

    GameState state;
    readonly SurvivalState survival = new SurvivalState();
    ReactorCore reactor;
    ColonyCity city;
    SpaceParallax backdrop;
    BurstFx fx;
    CameraShake shake;
    Hud hud;
    ClimateView climate;
    FrostOverlay frost;
    float incomeTimer, saveTimer, vignetteTimer;

    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.Portrait;
        state = SaveSystem.Load();
        GameRules.Normalize(state);

        // Изометрическая камера: ширина сцены подгоняется под экран
        var cam = Camera.main != null
            ? Camera.main
            : new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(3.6f / cam.aspect, 4.5f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Fx.Hex(0x05070D);
        cam.transform.rotation = Quaternion.Euler(30f, 45f, 0f);
        cam.transform.position = new Vector3(0f, 1.6f, 0f) - cam.transform.forward * 30f;
        if (cam.GetComponent<PhysicsRaycaster>() == null) cam.gameObject.AddComponent<PhysicsRaycaster>();
        shake = cam.gameObject.AddComponent<CameraShake>();

        // Космический фон: параллакс, туманность, обломки и планета
        backdrop = New<SpaceParallax>("Parallax");
        backdrop.Build(cam);

        city = New<ColonyCity>("City");
        city.Build(cam);

        reactor = New<ReactorCore>("Reactor");
        reactor.transform.position = new Vector3(0f, 2.5f, 0f);
        reactor.Build(cam);

        fx = New<BurstFx>("Fx");
        fx.Build(cam);

        hud = Hud.Create();
        hud.HuntLevel = state.monsterLevel;
        hud.UpgradeClicked += i => Apply(GameRules.StartBuild(state, i));
        hud.ResearchClicked += i => Apply(GameRules.StartResearch(state, i));
        hud.TrainClicked += t => Apply(GameRules.StartTrain(state, t, GameRules.MaxTrain(state, t)));
        hud.SpeedUpClicked += q => Apply(GameRules.SpeedUp(state, q));
        hud.HeroActionClicked += OnHeroAction;
        hud.RecruitClicked += OnRecruit;
        hud.HuntClicked += OnHunt;
        hud.WheelClicked += OnWheel;

        // Климат: панель во вкладке «База» и иней по краям экрана (уйдёт в блоке 6)
        var baseTab = hud.transform.Find("БАЗА");
        climate = ClimateView.Create(baseTab != null ? baseTab : hud.transform);
        frost = FrostOverlay.Create((RectTransform)hud.transform);

        // Тап по реактору чисто косметический
        reactor.Tapped += _ =>
        {
            fx.Burst(reactor.transform.position, 8);
            Haptics.Tick();
        };

        CatchUp();
    }

    static T New<T>(string name) where T : Component => new GameObject(name).AddComponent<T>();

    void Update()
    {
        int built = GameRules.TryCompleteBuild(state);
        if (built >= 0) Celebrate(GameRules.Names[built] + ": УР. " + GameRules.Level(state, built));

        int trained = GameRules.TryCompleteTrain(state);
        if (trained > 0) Celebrate("ОБУЧЕНО СОЛДАТ: " + trained);

        int tech = GameRules.TryCompleteResearch(state);
        if (tech >= 0) Celebrate(GameRules.TechNames[tech] + ": УР. " + state.research[tech]);

        incomeTimer += Time.deltaTime;
        if (incomeTimer >= 1f)
        {
            incomeTimer -= 1f;
            int before = state.residents;
            GameRules.Tick(state, 1f);
            int lost = before - state.residents;
            if (lost > 0) WarnCold(lost);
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

    // Доход, лечение и мороз за время, пока игра была закрыта или свёрнута
    void CatchUp()
    {
        int before = state.residents;
        float gained = Offline.Catch(state);
        int lost = before - state.residents;
        Refresh();
        if (lost > 0) hud.FloatText("ЗА ВРЕМЯ ОТСУТСТВИЯ МОРОЗ УНЁС " + lost, Fx.Red);
        else if (gained >= 100f) hud.FloatText("ОФЛАЙН: +" + GameRules.Fmt(gained) + " ЛОМА", Fx.Amber);
    }

    void WarnCold(int lost)
    {
        hud.FloatText("МОРОЗ: ПОГИБЛО " + lost, Fx.Red);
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
        Haptics.Tick();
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

    void OnHunt(int level)
    {
        if (state.stamina < GameRules.HuntStamina) return;
        int unlocked = state.monsterLevel;
        bool win = GameRules.Hunt(state, level, out int dead, out int hurt, out string shardHero);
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

    void SaveAndRefresh()
    {
        SaveSystem.Save(state);
        Refresh();
    }

    void Refresh()
    {
        reactor.Level = state.reactorLevel;
        city.Level = state.reactorLevel;
        hud.SetState(state);
        climate.Set(state);
        frost.Set(state.temperature);

        // Единая система состояний раздаёт значения всем эффектам
        survival.Refresh(state);
        backdrop.Apply(survival.Current);
    }

    void OnApplicationPause(bool paused)
    {
        if (hud == null) return;
        if (paused) SaveSystem.Save(state);
        else CatchUp();
    }

    void OnApplicationQuit() => SaveSystem.Save(state);
}
