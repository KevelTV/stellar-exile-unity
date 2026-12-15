using System;
using UnityEngine;

// Задания: главы (разовые цели с наградой), ежедневные задания с сундуками активности
// и награда за вход по семидневному кругу. Вся логика здесь, интерфейс в HudQuests.cs.
// Все цели и награды собраны в таблицах ниже: для баланса правь только числа
public static class Quests
{
    public const int CatChapter = 0, CatDaily = 1, CatChest = 2, CatLogin = 3;

    // Награда: золото, лом, топливо, опыт героев, осколки случайного героя
    public struct Reward
    {
        public int Gold, Scrap, Fuel, Xp, Shards;

        public Reward(int gold = 0, int scrap = 0, int fuel = 0, int xp = 0, int shards = 0)
        {
            Gold = gold; Scrap = scrap; Fuel = fuel; Xp = xp; Shards = shards;
        }
    }

    // Что считают ежедневные задания. Порядок = номер ячейки счётчика в GameState.qDaily
    public enum Kind { Build, Train, Hunt, Expedition, HeroUp, Research }
    public const int KindCount = 6;

    public class Daily
    {
        public string Title;
        public Kind Kind;
        public int Target, Activity;
        public Reward Reward;
        public Daily(string title, Kind kind, int target, int activity, Reward reward)
        {
            Title = title; Kind = kind; Target = target; Activity = activity; Reward = reward;
        }
    }

    public static readonly Daily[] Dailies =
    {
        new Daily("Начать стройку или улучшение", Kind.Build, 1, 20, new Reward(gold: 20, scrap: 150)),
        new Daily("Обучить 30 солдат", Kind.Train, 30, 20, new Reward(scrap: 200, fuel: 60)),
        new Daily("Провести 2 охоты", Kind.Hunt, 2, 20, new Reward(gold: 25, xp: 80)),
        new Daily("Отправить экспедицию", Kind.Expedition, 1, 20, new Reward(gold: 20, fuel: 100)),
        new Daily("Прокачать героя 2 раза", Kind.HeroUp, 2, 20, new Reward(gold: 30, scrap: 150)),
        new Daily("Начать исследование", Kind.Research, 1, 20, new Reward(gold: 25, scrap: 200)),
    };

    // Сундуки активности: порог очков и награда
    public static readonly int[] ChestAt = { 40, 80, 120 };
    public static readonly Reward[] ChestReward =
    {
        new Reward(gold: 40, scrap: 300),
        new Reward(gold: 80, fuel: 200, xp: 150),
        new Reward(gold: 150, scrap: 800, shards: 2),
    };

    // Награды за вход по дням круга
    public static readonly Reward[] LoginReward =
    {
        new Reward(gold: 20, scrap: 200),
        new Reward(scrap: 300, fuel: 100),
        new Reward(gold: 40, xp: 100),
        new Reward(scrap: 500, fuel: 200),
        new Reward(gold: 60),
        new Reward(scrap: 800, fuel: 300),
        new Reward(gold: 150, xp: 300, shards: 2),
    };

    // ---------------------------------------------------------------- главы

    // Чем меряем цель главы
    public enum Metric { Reactor, Building, Troops, Heroes, Monster, Tech, Residents, Governor }

    public class Chapter
    {
        public Metric Metric;
        public int Arg, Target;
        public Reward Reward;
        public Chapter(Metric metric, int arg, int target, Reward reward)
        {
            Metric = metric; Arg = arg; Target = target; Reward = reward;
        }
    }

    // Цели идут примерно в порядке прохождения. Забранные уходят вниз списка
    public static readonly Chapter[] Chapters =
    {
        new Chapter(Metric.Building, GameRules.Furnace, 1, new Reward(gold: 30, scrap: 200)),
        new Chapter(Metric.Building, GameRules.Scrapyard, 1, new Reward(gold: 30, scrap: 200)),
        new Chapter(Metric.Building, GameRules.Housing, 1, new Reward(gold: 40, scrap: 250)),
        new Chapter(Metric.Reactor, 0, 2, new Reward(gold: 50, scrap: 300)),
        new Chapter(Metric.Residents, 0, 10, new Reward(gold: 40, fuel: 100)),
        new Chapter(Metric.Building, GameRules.Barracks, 1, new Reward(gold: 50, scrap: 300, fuel: 100)),
        new Chapter(Metric.Troops, 0, 50, new Reward(gold: 60, scrap: 400)),
        new Chapter(Metric.Building, GameRules.Refinery, 1, new Reward(gold: 50, fuel: 200)),
        new Chapter(Metric.Reactor, 0, 3, new Reward(gold: 80, scrap: 500)),
        new Chapter(Metric.Building, GameRules.Camp, 1, new Reward(gold: 60, xp: 150)),
        new Chapter(Metric.Heroes, 0, 1, new Reward(gold: 70, shards: 1)),
        new Chapter(Metric.Building, GameRules.Lab, 1, new Reward(gold: 70, scrap: 400, fuel: 200)),
        new Chapter(Metric.Tech, 0, 3, new Reward(gold: 80, scrap: 500)),
        new Chapter(Metric.Building, GameRules.Infirmary, 1, new Reward(gold: 70, scrap: 400)),
        new Chapter(Metric.Building, GameRules.Beacon, 1, new Reward(gold: 90, scrap: 500, fuel: 250)),
        new Chapter(Metric.Monster, 0, 3, new Reward(gold: 100, xp: 250)),
        new Chapter(Metric.Reactor, 0, 5, new Reward(gold: 150, scrap: 900, fuel: 400)),
        new Chapter(Metric.Heroes, 0, 3, new Reward(gold: 150, shards: 2)),
        new Chapter(Metric.Residents, 0, 30, new Reward(gold: 120, fuel: 300)),
        new Chapter(Metric.Troops, 0, 200, new Reward(gold: 160, scrap: 1000)),
        new Chapter(Metric.Governor, 0, 5, new Reward(gold: 200, scrap: 1200, shards: 3)),
        new Chapter(Metric.Reactor, 0, 8, new Reward(gold: 300, scrap: 2000, fuel: 800)),
    };

    public static int ChapterValue(GameState s, int i)
    {
        var c = Chapters[i];
        switch (c.Metric)
        {
            case Metric.Reactor: return s.reactorLevel;
            case Metric.Building: return GameRules.Level(s, c.Arg);
            case Metric.Troops: return GameRules.TotalTroops(s);
            case Metric.Heroes: return s.heroes != null ? s.heroes.Count : 0;
            case Metric.Monster: return s.monsterLevel;
            case Metric.Tech:
                int sum = 0;
                for (int t = 0; t < s.research.Length; t++) sum += s.research[t];
                return sum;
            case Metric.Residents: return s.residents;
            default: return s.govLevel;
        }
    }

    public static string ChapterTitle(int i)
    {
        var c = Chapters[i];
        switch (c.Metric)
        {
            case Metric.Reactor: return "Реактор: уровень " + c.Target;
            case Metric.Building: return GameRules.Names[c.Arg] + (c.Target <= 1 ? ": построить" : ": уровень " + c.Target);
            case Metric.Troops: return "Армия: " + c.Target + " солдат";
            case Metric.Heroes: return "Героев в отряде: " + c.Target;
            case Metric.Monster: return "Открыть тварь уровня " + c.Target;
            case Metric.Tech: return "Исследования: суммарно " + c.Target + " ур.";
            case Metric.Residents: return "Жителей: " + c.Target;
            default: return "Уровень губернатора: " + c.Target;
        }
    }

    // 0 можно забрать, 1 в процессе, 2 уже получено
    public static int ChapterStatus(GameState s, int i)
    {
        if ((s.qChapterMask & (1L << i)) != 0) return 2;
        return ChapterValue(s, i) >= Chapters[i].Target ? 0 : 1;
    }

    public static int ChapterDone(GameState s)
    {
        int n = 0;
        for (int i = 0; i < Chapters.Length; i++)
            if ((s.qChapterMask & (1L << i)) != 0) n++;
        return n;
    }

    // ---------------------------------------------------------------- ежедневные

    // Приводит поля к нормальному виду и сбрасывает ежедневное с наступлением нового дня
    public static void Normalize(GameState s)
    {
        if (s.qDaily == null || s.qDaily.Length != KindCount) s.qDaily = new int[KindCount];
        long today = GameRules.Today;
        if (s.qDay == today) return;
        s.qDay = today;
        Array.Clear(s.qDaily, 0, s.qDaily.Length);
        s.qDailyMask = 0;
        s.qActivity = 0;
        s.qChestMask = 0;
    }

    // Засчитывает действие в ежедневные задания
    public static void Progress(GameState s, Kind kind, int n = 1)
    {
        Normalize(s);
        s.qDaily[(int)kind] += n;
    }

    public static int DailyValue(GameState s, int i) => s.qDaily[(int)Dailies[i].Kind];
    public static bool DailyClaimed(GameState s, int i) => (s.qDailyMask & (1 << i)) != 0;
    public static bool DailyReady(GameState s, int i) => !DailyClaimed(s, i) && DailyValue(s, i) >= Dailies[i].Target;
    public static bool ChestClaimed(GameState s, int k) => (s.qChestMask & (1 << k)) != 0;
    public static bool ChestReady(GameState s, int k) => !ChestClaimed(s, k) && s.qActivity >= ChestAt[k];

    // ---------------------------------------------------------------- вход

    public static bool LoginReady(GameState s) => s.loginDay != GameRules.Today;

    // Номер дня круга (0..6), который можно забрать сейчас; -1, если сегодня уже забрано
    public static int LoginNext(GameState s)
    {
        if (!LoginReady(s)) return -1;
        return s.loginDay == GameRules.Today - 1 ? s.loginStreak % 7 : 0;
    }

    // Сколько дней круга уже показано как полученные
    public static int LoginDone(GameState s)
    {
        if (!LoginReady(s)) return (s.loginStreak - 1) % 7 + 1;
        return LoginNext(s);
    }

    // ---------------------------------------------------------------- получение

    // Забирает награду. Возвращает текст для экрана или null, если забрать нельзя
    public static string Claim(GameState s, int cat, int index)
    {
        Normalize(s);
        Reward r;
        switch (cat)
        {
            case CatChapter:
                if (index < 0 || index >= Chapters.Length || ChapterStatus(s, index) != 0) return null;
                s.qChapterMask |= 1L << index;
                r = Chapters[index].Reward;
                break;
            case CatDaily:
                if (index < 0 || index >= Dailies.Length || !DailyReady(s, index)) return null;
                s.qDailyMask |= 1 << index;
                s.qActivity += Dailies[index].Activity;
                r = Dailies[index].Reward;
                break;
            case CatChest:
                if (index < 0 || index >= ChestAt.Length || !ChestReady(s, index)) return null;
                s.qChestMask |= 1 << index;
                r = ChestReward[index];
                break;
            default:
                int next = LoginNext(s);
                if (next < 0) return null;
                s.loginStreak = next == 0 ? 1 : s.loginStreak + 1;
                s.loginDay = GameRules.Today;
                r = LoginReward[next];
                break;
        }
        return Give(s, r);
    }

    static string Give(GameState s, Reward r)
    {
        s.gold += r.Gold;
        s.scrap += r.Scrap;
        s.fuel += r.Fuel;
        s.heroXp += r.Xp;
        string hero = null;
        if (r.Shards > 0 && s.heroes != null && s.heroes.Count > 0)
        {
            var h = s.heroes[UnityEngine.Random.Range(0, s.heroes.Count)];
            h.shards += r.Shards;
            hero = h.name;
        }
        return "НАГРАДА: " + RewardText(r) + (hero != null ? " · осколки: " + hero : "");
    }

    public static string RewardText(Reward r)
    {
        var parts = new System.Collections.Generic.List<string>();
        if (r.Gold > 0) parts.Add(r.Gold + " зол.");
        if (r.Scrap > 0) parts.Add(r.Scrap + " лома");
        if (r.Fuel > 0) parts.Add(r.Fuel + " топл.");
        if (r.Xp > 0) parts.Add(r.Xp + " опыта");
        if (r.Shards > 0) parts.Add(r.Shards + " осколк.");
        return string.Join(", ", parts);
    }

    // Сколько наград ждёт игрока: для красной точки на полосе заданий
    public static int ClaimableCount(GameState s)
    {
        Normalize(s);
        int n = LoginReady(s) ? 1 : 0;
        for (int i = 0; i < Chapters.Length; i++) if (ChapterStatus(s, i) == 0) n++;
        for (int i = 0; i < Dailies.Length; i++) if (DailyReady(s, i)) n++;
        for (int k = 0; k < ChestAt.Length; k++) if (ChestReady(s, k)) n++;
        return n;
    }
}
