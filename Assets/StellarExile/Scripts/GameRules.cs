using System.Collections.Generic;
using UnityEngine;

public static class GameRules
{
    public const int Reactor = 0, Scrapyard = 1, Refinery = 2, Barracks = 3, Camp = 4, Lab = 5, Infirmary = 6,
        Furnace = 7, Housing = 8, Beacon = 9, BuildingCount = 10;
    public const int QBuild = 0, QTrain = 1, QResearch = 2;
    public const int TechMining = 0, TechWeapons = 1, TechEngineering = 2, TechMedicine = 3, TechCount = 4;
    public const int Infantry = 0, Lancer = 1, Marksman = 2, TroopTypes = 3;
    public const int MaxLevel = 30, MaxTech = 10, MaxMonster = 30, MaxHeroes = 8;
    public const int MaxStars = 5, SkillCount = 2, GearSlots = 3;
    public const int RecruitGold = 100, DupeShards = 10, ShardDrop = 1;
    public const int MaxStamina = 120, HuntStamina = 10;
    public const int SoldiersPerBarracks = 50, WoundedPerInfirmary = 100, HealPerMinPerLevel = 12;
    const float OfflineCapSeconds = 8f * 3600f;

    public static readonly string[] Names =
        { "РЕАКТОР", "СВАЛКА", "ТОПЛИВНЫЙ ЗАВОД", "КАЗАРМА", "ЛАГЕРЬ ПОДГОТОВКИ", "ЛАБОРАТОРИЯ", "ЛАЗАРЕТ",
          "ПЕЧЬ", "ЖИЛОЙ БЛОК", "СИГНАЛЬНЫЙ МАЯК" };
    public static readonly string[] TechNames = { "ДОБЫЧА", "ОРУЖИЕ", "ИНЖЕНЕРИЯ", "ПОЛЕВАЯ МЕДИЦИНА" };
    public static readonly string[] TroopNames = { "ШТУРМОВИКИ", "КОПЕЙЩИКИ", "СНАЙПЕРЫ" };
    public static readonly string[] SkillNames = { "НАТИСК", "ВЫЖИВАНИЕ" };
    public static readonly string[] GearNames = { "ОРУЖИЕ", "БРОНЯ", "МОДУЛЬ" };
    static readonly int[] TroopPowerK = { 6, 9, 12 };
    static readonly int[] TroopScrapK = { 20, 30, 45 };
    static readonly int[] TroopFuelK = { 8, 14, 22 };
    static readonly int[] TroopSecondsK = { 2, 3, 4 };
    static readonly int[] UnlockAt = { 1, 1, 2, 3, 5, 4, 4, 1, 2, 5 };
    static readonly int[] ScrapK = { 0, 150, 200, 250, 300, 350, 400, 150, 250, 500 };
    static readonly int[] FuelK = { 0, 0, 0, 100, 150, 200, 200, 0, 0, 250 };

    // Пул героев для призыва. Первые два — стартовые
    static readonly string[] PoolNames =
        { "Инженер Вега", "Пилот Орин", "Снайпер Кайра", "Медик Ноа", "Капитан Рейн", "Техник Зои", "Штурмовик Дрейк", "Разведчик Лис" };
    static readonly string[] PoolRarity =
        { "Редкий", "Обычный", "Редкий", "Обычный", "Эпический", "Обычный", "Эпический", "Редкий" };

    public static long Now => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();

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
        switch (UnityEngine.Random.Range(0, 4))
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
    }

    // Чинит старые и пустые сохранения
    public static void Normalize(GameState s)
    {
        if (s.buildings == null || s.buildings.Length != BuildingCount - 1)
            System.Array.Resize(ref s.buildings, BuildingCount - 1);
        if (s.research == null || s.research.Length != TechCount)
            System.Array.Resize(ref s.research, TechCount);
        if (s.troopCounts == null || s.troopCounts.Length != TroopTypes)
            System.Array.Resize(ref s.troopCounts, TroopTypes);
        if (s.woundedCounts == null || s.woundedCounts.Length != TroopTypes)
            System.Array.Resize(ref s.woundedCounts, TroopTypes);

        Quests.Normalize(s);

        // Миграция первой версии армии: старые солдаты становятся штурмовиками
        if (s.troops > 0) s.troopCounts[Infantry] += s.troops;
        s.troops = 0;

        for (int t = 0; t < TroopTypes; t++)
        {
            s.troopCounts[t] = Mathf.Max(0, s.troopCounts[t]);
            s.woundedCounts[t] = Mathf.Max(0, s.woundedCounts[t]);
        }
        s.trainType = Mathf.Clamp(s.trainType, 0, TroopTypes - 1);
        s.trainCount = Mathf.Max(0, s.trainCount);

        if (s.heroes == null) s.heroes = new List<HeroData>();
        if (s.heroes.Count == 0)
        {
            s.heroes.Add(new HeroData { name = PoolNames[0], rarity = PoolRarity[0] });
            s.heroes.Add(new HeroData { name = PoolNames[1], rarity = PoolRarity[1] });
        }
        foreach (var h in s.heroes)
        {
            if (h.rarity == null) h.rarity = "Обычный";
            if (h.skills == null || h.skills.Length != SkillCount) h.skills = new int[SkillCount];
            if (h.gear == null || h.gear.Length != GearSlots) h.gear = new int[GearSlots];
            h.level = Mathf.Max(1, h.level);
            h.stars = Mathf.Clamp(h.stars, 1, MaxStars);
            h.shards = Mathf.Max(0, h.shards);
            for (int k = 0; k < SkillCount; k++) h.skills[k] = Mathf.Clamp(h.skills[k], 0, h.stars);
            for (int g = 0; g < GearSlots; g++) h.gear[g] = Mathf.Clamp(h.gear[g], 0, GearCap(h));
        }

        s.reactorLevel = Mathf.Clamp(s.reactorLevel, 1, MaxLevel);
        s.govLevel = Mathf.Max(1, s.govLevel);
        s.monsterLevel = Mathf.Clamp(s.monsterLevel, 1, MaxMonster);
        s.stamina = Mathf.Clamp(s.stamina, 0f, MaxStamina);

        // Очередь без времени окончания считается пустой
        if (s.buildIndex >= BuildingCount || (s.buildIndex >= 0 && s.buildEndUnix <= 0)) s.buildIndex = -1;
        if (s.researchIndex >= TechCount || (s.researchIndex >= 0 && s.researchEndUnix <= 0)) s.researchIndex = -1;
        if (s.trainCount > 0 && s.trainEndUnix <= 0) s.trainCount = 0;

        if (WoundedTotal(s) == 0) s.healAcc = 0f;

        // Климат и жители читают уровни зданий, поэтому идут после изменения размера buildings
        Climate.Normalize(s);
        Residents.Normalize(s);
        Recalc(s);
    }

    // --- Очереди и ускорение ---

    static bool Busy(GameState s, int q) =>
        q == QBuild ? s.buildIndex >= 0 : q == QTrain ? s.trainCount > 0 : s.researchIndex >= 0;

    static long EndOf(GameState s, int q) =>
        q == QBuild ? s.buildEndUnix : q == QTrain ? s.trainEndUnix : s.researchEndUnix;

    public static int SecondsLeft(GameState s, int q) =>
        Busy(s, q) ? (int)System.Math.Max(0L, EndOf(s, q) - Now) : 0;

    // 1 золото за 10 секунд
    public static int SpeedUpCost(GameState s, int q) => Mathf.Max(1, Mathf.CeilToInt(SecondsLeft(s, q) / 10f));

    public static bool SpeedUp(GameState s, int q)
    {
        if (!Busy(s, q)) return false;
        int cost = SpeedUpCost(s, q);
        if (s.gold < cost) return false;
        s.gold -= cost;
        if (q == QBuild) s.buildEndUnix = Now;
        else if (q == QTrain) s.trainEndUnix = Now;
        else s.researchEndUnix = Now;
        return true;
    }

    static float TimeMult(GameState s) => 1f - 0.04f * s.research[TechEngineering];

    // --- Здания ---

    public static int Level(GameState s, int i) => i == Reactor ? s.reactorLevel : s.buildings[i - 1];

    public static int ScrapCost(GameState s, int i)
    {
        int l = Level(s, i);
        return i == Reactor ? 500 * l * l : ScrapK[i] * (l + 1) * (l + 1);
    }

    public static int FuelCost(GameState s, int i)
    {
        int l = Level(s, i);
        if (i == Reactor) return l >= 3 ? 150 * l * l : 0;
        return FuelK[i] * (l + 1) * (l + 1);
    }

    public static int BuildSeconds(GameState s, int i)
    {
        int t = Level(s, i) + 1;
        return Mathf.Max(1, Mathf.RoundToInt((i == Reactor ? 10 : 5) * t * t * TimeMult(s)));
    }

    // null = можно строить, иначе причина
    public static string BlockReason(GameState s, int i)
    {
        int l = Level(s, i);
        if (l >= MaxLevel) return "МАКС. УРОВЕНЬ";
        if (s.buildIndex >= 0) return "ОЧЕРЕДЬ ЗАНЯТА";
        if (i == Reactor)
        {
            if (Level(s, Scrapyard) < l) return "НУЖНА СВАЛКА УР. " + l;
        }
        else
        {
            int need = Mathf.Max(UnlockAt[i], l + 1);
            if (s.reactorLevel < need) return "НУЖЕН РЕАКТОР УР. " + need;
        }
        if (s.scrap < ScrapCost(s, i) || s.fuel < FuelCost(s, i)) return "НЕ ХВАТАЕТ РЕСУРСОВ";
        return null;
    }

    public static bool StartBuild(GameState s, int i)
    {
        if (i < 0 || i >= BuildingCount || BlockReason(s, i) != null) return false;
        int seconds = BuildSeconds(s, i);
        s.scrap -= ScrapCost(s, i);
        s.fuel -= FuelCost(s, i);
        s.buildIndex = i;
        s.buildEndUnix = Now + seconds;
        return true;
    }

    // Возвращает индекс достроенного здания или -1
    public static int TryCompleteBuild(GameState s)
    {
        if (s.buildIndex < 0 || Now < s.buildEndUnix) return -1;
        int i = s.buildIndex;
        if (i == Reactor) s.reactorLevel++;
        else s.buildings[i - 1]++;
        s.buildIndex = -1;
        AddGovXp(s, 20 * Level(s, i));
        Recalc(s);
        return i;
    }

    public static string Effect(GameState s, int i)
    {
        switch (i)
        {
            case Reactor: return "Лимит зданий: ур. " + s.reactorLevel + " · героев: ур. " + HeroCap(s) + " · звёзд: " + StarCap(s);
            case Scrapyard: return "Лом: " + ScrapPerSec(s).ToString("0.#") + "/с";
            case Refinery: return "Топливо: " + FuelPerSec(s).ToString("0.#") + "/с";
            case Barracks: return "Вместимость: " + TroopCap(s) + " солдат";
            case Camp: return "Опыт героев: " + HeroXpPerSec(s).ToString("0.#") + "/с";
            case Lab: return "Исследования до ур. " + Mathf.Min(Level(s, Lab), MaxTech);
            case Furnace: return Climate.FurnaceInfo(s);
            case Housing: return "Жильё: " + Residents.Cap(s) + " · жители " + s.residents;
            case Beacon: return "Разведка: +" + (5 * Level(s, Beacon)) + "% к шансу охоты";
            default: return "Лечит " + HealPerMin(s) + "/мин · вмест. " + WoundedCap(s);
        }
    }

    // --- Добыча ---

    static float Bonus(GameState s) => (1f + 0.02f * (s.govLevel - 1)) * (1f + 0.05f * s.research[TechMining]);
    public static float ScrapPerSec(GameState s) => (10f + 5f * Level(s, Scrapyard)) * Bonus(s);
    public static float FuelPerSec(GameState s) => 3f * Level(s, Refinery) * Bonus(s);
    public static float HeroXpPerSec(GameState s) => 0.5f * Level(s, Camp);

    public static void Tick(GameState s, float seconds)
    {
        // Сначала печь жжёт топливо и двигает температуру, потом считается производство
        Life.Tick(s, seconds);
        float mult = Life.ProductionMult(s);

        s.scrap += ScrapPerSec(s) * seconds * mult;
        s.fuel += FuelPerSec(s) * seconds * mult;
        s.heroXp += HeroXpPerSec(s) * seconds;
        s.stamina = Mathf.Min(MaxStamina, s.stamina + seconds / 60f);
        Heal(s, seconds);
        Residents.Tick(s, seconds);
    }

    // Начисляет доход за время отсутствия (не больше 8 часов). Возвращает полученный лом
    public static float ApplyOffline(GameState s)
    {
        long now = Now;
        if (s.lastSeenUnix <= 0)
        {
            s.lastSeenUnix = now;
            return 0f;
        }
        float seconds = Mathf.Clamp((float)(now - s.lastSeenUnix), 0f, OfflineCapSeconds);
        s.lastSeenUnix = now;
        float before = s.scrap;
        Tick(s, seconds);
        return s.scrap - before;
    }

    // --- Армия ---

    public static int TroopCap(GameState s) => SoldiersPerBarracks * Level(s, Barracks);
    public static int TroopPowerEach(int t) => TroopPowerK[t];
    public static int TroopScrap(int t) => TroopScrapK[t];
    public static int TroopFuel(int t) => TroopFuelK[t];
    public static int TroopSpeed(int t) => TroopSecondsK[t];

    public static int TotalTroops(GameState s)
    {
        int n = 0;
        foreach (int c in s.troopCounts) n += c;
        return n;
    }

    public static int WoundedTotal(GameState s)
    {
        int n = 0;
        foreach (int c in s.woundedCounts) n += c;
        return n;
    }

    public static int TroopPower(GameState s)
    {
        float sum = 0f;
        for (int t = 0; t < TroopTypes; t++) sum += s.troopCounts[t] * TroopPowerK[t];
        return Mathf.RoundToInt(sum * (1f + 0.05f * s.research[TechWeapons]));
    }

    public static int HealPerMin(GameState s) => HealPerMinPerLevel * Level(s, Infirmary);
    public static int WoundedCap(GameState s) => WoundedPerInfirmary * Level(s, Infirmary);

    // Раненые лечатся по одному и возвращаются в строй
    static void Heal(GameState s, float seconds)
    {
        int hurt = WoundedTotal(s);
        if (hurt == 0)
        {
            s.healAcc = 0f;
            return;
        }
        s.healAcc += HealPerMin(s) / 60f * seconds;
        int k = Mathf.Min(hurt, Mathf.FloorToInt(s.healAcc));
        if (k <= 0) return;
        s.healAcc -= k;
        for (int t = 0; t < TroopTypes && k > 0; t++)
        {
            int m = Mathf.Min(s.woundedCounts[t], k);
            s.woundedCounts[t] -= m;
            s.troopCounts[t] += m;
            k -= m;
        }
        Recalc(s);
    }

    public static int TrainSeconds(GameState s, int type, int count) =>
        Mathf.Max(1, Mathf.RoundToInt(TroopSecondsK[type] * count * TimeMult(s)));

    // Сколько солдат типа можно обучить сейчас: по месту и по ресурсам
    public static int MaxTrain(GameState s, int type)
    {
        if (s.trainCount > 0) return 0;
        int room = TroopCap(s) - TotalTroops(s);
        int afford = Mathf.Min(
            Mathf.FloorToInt(s.scrap / TroopScrapK[type]),
            Mathf.FloorToInt(s.fuel / TroopFuelK[type]));
        return Mathf.Max(0, Mathf.Min(room, afford));
    }

    public static bool StartTrain(GameState s, int type, int count)
    {
        if (type < 0 || type >= TroopTypes || count < 1 || count > MaxTrain(s, type)) return false;
        s.scrap -= count * TroopScrapK[type];
        s.fuel -= count * TroopFuelK[type];
        s.trainType = type;
        s.trainCount = count;
        s.trainEndUnix = Now + TrainSeconds(s, type, count);
        return true;
    }

    // Возвращает число обученных солдат или 0
    public static int TryCompleteTrain(GameState s)
    {
        if (s.trainCount <= 0 || Now < s.trainEndUnix) return 0;
        int count = s.trainCount;
        s.troopCounts[s.trainType] += count;
        s.trainCount = 0;
        Recalc(s);
        return count;
    }

    // Потери в процентах. Учитывают исследования, день события и навык «Выживание» отряда
    public static int LossPercent(GameState s, bool win) =>
        Mathf.RoundToInt((win ? 3f : 20f) * (1f - 0.08f * s.research[TechMedicine]) * DefenseMult * (1f - SurvivalBonus(s)));

    // --- Исследования ---

    public static string TechEffect(GameState s, int i)
    {
        int l = s.research[i];
        switch (i)
        {
            case TechMining: return "Добыча лома и топлива: +" + 5 * l + "%";
            case TechWeapons: return "Сила солдат: +" + 5 * l + "%";
            case TechEngineering: return "Время стройки, обучения, науки: -" + 4 * l + "%";
            default: return "Потери в бою: -" + 8 * l + "%";
        }
    }

    public static int TechScrap(GameState s, int i)
    {
        int t = s.research[i] + 1;
        return 400 * t * t;
    }

    public static int TechFuel(GameState s, int i)
    {
        int t = s.research[i] + 1;
        return 200 * t * t;
    }

    public static int TechSeconds(GameState s, int i)
    {
        int t = s.research[i] + 1;
        return Mathf.Max(1, Mathf.RoundToInt(20 * t * t * TimeMult(s)));
    }

    // null = можно исследовать, иначе причина
    public static string TechBlock(GameState s, int i)
    {
        int l = s.research[i];
        if (l >= MaxTech) return "МАКС. УРОВЕНЬ";
        if (s.researchIndex >= 0) return "ЛАБОРАТОРИЯ ЗАНЯТА";
        if (Level(s, Lab) < l + 1) return "ЛАБОРАТОРИЯ УР. " + (l + 1);
        if (s.scrap < TechScrap(s, i) || s.fuel < TechFuel(s, i)) return "НЕ ХВАТАЕТ РЕСУРСОВ";
        return null;
    }

    public static bool StartResearch(GameState s, int i)
    {
        if (i < 0 || i >= TechCount || TechBlock(s, i) != null) return false;
        int seconds = TechSeconds(s, i);
        s.scrap -= TechScrap(s, i);
        s.fuel -= TechFuel(s, i);
        s.researchIndex = i;
        s.researchEndUnix = Now + seconds;
        return true;
    }

    // Возвращает индекс завершённого исследования или -1
    public static int TryCompleteResearch(GameState s)
    {
        if (s.researchIndex < 0 || Now < s.researchEndUnix) return -1;
        int i = s.researchIndex;
        s.research[i]++;
        s.researchIndex = -1;
        AddGovXp(s, 30 * s.research[i]);
        Recalc(s);
        return i;
    }

    // --- Губернатор ---

    public static int GovXpNeed(GameState s) => 100 * s.govLevel;

    public static void AddGovXp(GameState s, int xp)
    {
        s.govXp += xp;
        while (s.govXp >= GovXpNeed(s))
        {
            s.govXp -= GovXpNeed(s);
            s.govLevel++;
        }
    }

    // --- Герои ---

    static float RarityMult(string r) => r == "Эпический" ? 2.2f : r == "Редкий" ? 1.5f : 1f;

    public static HeroData FindHero(GameState s, string name)
    {
        foreach (var h in s.heroes)
            if (h.name == name) return h;
        return null;
    }

    // Уровень × звёзды × снаряжение × навык «Натиск»
    public static int HeroPower(HeroData h)
    {
        int gearSum = 0;
        foreach (int g in h.gear) gearSum += g;
        float baseP = RarityMult(h.rarity) * (100 + 40 * h.level);
        float stars = 1f + 0.25f * (h.stars - 1);
        float gear = 1f + 0.05f * gearSum;
        float skill = 1f + 0.05f * h.skills[0];
        return Mathf.RoundToInt(baseP * stars * gear * skill);
    }

    public static int HeroCap(GameState s) => s.reactorLevel * 5;
    public static int HeroCost(HeroData h) => 50 * h.level * h.level;
    public static int StarCap(GameState s) => Mathf.Min(MaxStars, 1 + s.reactorLevel / 6);
    public static int StarShards(HeroData h) => 10 * h.stars * h.stars;
    public static int SkillGold(HeroData h, int k) => 10 * (h.skills[k] + 1) * (h.skills[k] + 1);
    public static int GearCap(HeroData h) => h.stars * 2;
    public static int GearScrap(int level) => 80 * (level + 1) * (level + 1);
    public static int GearFuel(int level) => 30 * (level + 1) * (level + 1);

    public static string SkillEffect(HeroData h, int k)
    {
        if (k == 0) return SkillNames[0] + " ур. " + h.skills[0] + ": сила героя +" + 5 * h.skills[0] + "%";
        return SkillNames[1] + " ур. " + h.skills[1] + ": потери в бою -" + 4 * h.skills[1] + "%, если герой в топ-3 отряда";
    }

    public static bool LevelUpHero(GameState s, int index)
    {
        if (index < 0 || index >= s.heroes.Count) return false;
        var h = s.heroes[index];
        int cost = HeroCost(h);
        if (h.level >= HeroCap(s) || s.heroXp < cost) return false;
        s.heroXp -= cost;
        h.level++;
        Recalc(s);
        return true;
    }

    public static bool StarUp(GameState s, int index)
    {
        if (index < 0 || index >= s.heroes.Count) return false;
        var h = s.heroes[index];
        int cost = StarShards(h);
        if (h.stars >= StarCap(s) || h.shards < cost) return false;
        h.shards -= cost;
        h.stars++;
        Recalc(s);
        return true;
    }

    public static bool SkillUp(GameState s, int index, int k)
    {
        if (index < 0 || index >= s.heroes.Count || k < 0 || k >= SkillCount) return false;
        var h = s.heroes[index];
        int cost = SkillGold(h, k);
        if (h.skills[k] >= h.stars || s.gold < cost) return false;
        s.gold -= cost;
        h.skills[k]++;
        Recalc(s);
        return true;
    }

    public static bool GearUp(GameState s, int index, int slot)
    {
        if (index < 0 || index >= s.heroes.Count || slot < 0 || slot >= GearSlots) return false;
        var h = s.heroes[index];
        int lv = h.gear[slot];
        int scrap = GearScrap(lv);
        int fuel = GearFuel(lv);
        if (lv >= GearCap(h) || s.scrap < scrap || s.fuel < fuel) return false;
        s.scrap -= scrap;
        s.fuel -= fuel;
        h.gear[slot]++;
        Recalc(s);
        return true;
    }

    // Призыв: новый герой или осколки за дубль. Возвращает текст результата или null, если нет золота
    public static string Recruit(GameState s)
    {
        if (s.heroes.Count >= MaxHeroes || s.gold < RecruitGold) return null;
        s.gold -= RecruitGold;

        int pick = UnityEngine.Random.Range(0, PoolNames.Length);
        string name = PoolNames[pick];
        var hero = FindHero(s, name);
        string result;
        if (hero == null)
        {
            s.heroes.Add(new HeroData { name = name, rarity = PoolRarity[pick] });
            result = "НОВЫЙ ГЕРОЙ: " + name;
        }
        else
        {
            hero.shards += DupeShards;
            result = "ДУБЛЬ: " + name + " +" + DupeShards + " ОСКОЛКОВ";
        }
        Recalc(s);
        return result;
    }

    // Три сильнейших героя по силе
    public static List<HeroData> SquadHeroes(GameState s)
    {
        var list = new List<HeroData>(s.heroes);
        list.Sort((a, b) => HeroPower(b).CompareTo(HeroPower(a)));
        if (list.Count > 3) list.RemoveRange(3, list.Count - 3);
        return list;
    }

    // Суммарный «Выживание» героев отряда, но не больше 30%
    public static float SurvivalBonus(GameState s)
    {
        int sum = 0;
        foreach (var h in SquadHeroes(s)) sum += h.skills[1];
        return Mathf.Min(0.3f, 0.04f * sum);
    }

    // Три сильнейших героя + армия + губернатор
    public static int SquadPower(GameState s)
    {
        int sum = 0;
        foreach (var h in SquadHeroes(s)) sum += HeroPower(h);
        return sum + TroopPower(s) + 200 * s.govLevel;
    }

    // --- Охота ---

    public static int MonsterPower(int level) => 250 * level + 50 * level * level;

    public static float WinChance(GameState s, int level) =>
        Mathf.Clamp01(((float)SquadPower(s) / MonsterPower(level) - 0.5f) / 0.5f +
                      0.05f * Level(s, Beacon));

    public static string RewardText(int level) =>
        Fmt(300 * level * HuntMult) + " лома, " + Fmt(100 * level * HuntMult) + " топл., " +
        30 * level * HuntMult + " опыта, " + (5 + 2 * level) * HuntMult + " зол.";

    // Выносливость тратится всегда. Потерянные солдаты либо гибнут, либо ранены (если есть место в лазарете).
    // true = победа. shardHero — имя героя, которому упал осколок (только при победе)
    public static bool Hunt(GameState s, int level, out int dead, out int wounded, out string shardHero)
    {
        dead = 0;
        wounded = 0;
        shardHero = null;
        level = Mathf.Clamp(level, 1, s.monsterLevel);
        if (s.stamina < HuntStamina) return false;
        s.stamina -= HuntStamina;

        float chance = WinChance(s, level);
        bool win = chance >= 1f || UnityEngine.Random.value < chance;
        int pct = LossPercent(s, win);

        var lostBy = new int[TroopTypes];
        int lostTotal = 0;
        for (int t = 0; t < TroopTypes; t++)
        {
            lostBy[t] = Mathf.RoundToInt(s.troopCounts[t] * pct / 100f);
            s.troopCounts[t] -= lostBy[t];
            lostTotal += lostBy[t];
        }

        int room = Mathf.Max(0, WoundedCap(s) - WoundedTotal(s));
        int saved = Mathf.Min(lostTotal, room);
        if (lostTotal > 0 && saved > 0)
        {
            var assigned = new int[TroopTypes];
            var remainders = new float[TroopTypes];
            int assignedTotal = 0;

            for (int t = 0; t < TroopTypes; t++)
            {
                float exact = lostBy[t] * (float)saved / lostTotal;
                assigned[t] = Mathf.FloorToInt(exact);
                remainders[t] = exact - assigned[t];
                assignedTotal += assigned[t];
            }

            while (assignedTotal < saved)
            {
                int best = -1;
                for (int t = 0; t < TroopTypes; t++)
                {
                    if (assigned[t] >= lostBy[t]) continue;
                    if (best < 0 || remainders[t] > remainders[best])
                        best = t;
                }

                if (best < 0) break;
                assigned[best]++;
                remainders[best] = -1f;
                assignedTotal++;
            }

            for (int t = 0; t < TroopTypes; t++)
            {
                s.woundedCounts[t] += assigned[t];
                wounded += assigned[t];
            }
        }
        dead = lostTotal - wounded;

        if (win)
        {
            s.scrap += 300 * level * HuntMult;
            s.fuel += 100 * level * HuntMult;
            s.heroXp += 30 * level * HuntMult;
            s.gold += (5 + 2 * level) * HuntMult;
            AddGovXp(s, 15 * level);
            if (level == s.monsterLevel && s.monsterLevel < MaxMonster) s.monsterLevel++;

            if (s.heroes.Count > 0)
            {
                var h = s.heroes[UnityEngine.Random.Range(0, s.heroes.Count)];
                h.shards += ShardDrop;
                shardHero = h.name;
            }
        }
        Recalc(s);
        return win;
    }

    // --- Общее ---


    public static void Recalc(GameState s)
    {
        int levels = s.reactorLevel;
        foreach (int b in s.buildings) levels += b;
        int tech = 0;
        foreach (int r in s.research) tech += r;
        s.battleRating = SquadPower(s) + 150 * levels + 100 * tech;
    }

    public static string Fmt(float v)
    {
        if (v >= 1000000f) return (v / 1000000f).ToString("0.#") + "M";
        if (v >= 10000f) return (v / 1000f).ToString("0.#") + "K";
        return Mathf.FloorToInt(v).ToString();
    }

    public static string Clock(int sec) =>
        sec >= 3600 ? $"{sec / 3600}:{sec / 60 % 60:00}:{sec % 60:00}" : $"{sec / 60}:{sec % 60:00}";
}
