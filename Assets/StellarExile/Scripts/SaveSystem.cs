using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class HeroData
{
    public string name;
    public int level = 1;
    public string rarity;
    public int stars = 1;         // 1..5
    public int shards;            // осколки на звёзды
    public int[] skills = new int[2];   // 0 = Натиск, 1 = Выживание
    public int[] gear = new int[3];     // 0 = оружие, 1 = броня, 2 = модуль
}

[Serializable]
public class GameState
{
    public int reactorLevel = 1;
    public int gold;
    public float scrap;
    public float fuel;
    public float heroXp;
    public int battleRating;
    public List<HeroData> heroes = new List<HeroData>();

    // Уровни: свалка, топливный завод, казарма, лагерь, лаборатория, лазарет, печь, жилой блок
    public int[] buildings = new int[8];
    public int buildIndex = -1;   // что строится, -1 = очередь свободна
    public long buildEndUnix;

    public int troops;            // старое поле первой версии армии, мигрирует в troopCounts[0]
    public int[] troopCounts = new int[3];
    public int[] woundedCounts = new int[3];
    public int trainType;         // какой тип обучается
    public int trainCount;        // сколько солдат обучается, 0 = свободно
    public long trainEndUnix;
    public float healAcc;         // дробная часть лечения

    // Уровни: добыча, оружие, инженерия, медицина
    public int[] research = new int[4];
    public int researchIndex = -1;
    public long researchEndUnix;

    public int govLevel = 1;
    public int govXp;
    public float stamina = 120f;
    public int monsterLevel = 1;  // самая сильная открытая тварь
    public long lastSeenUnix;
    public long wheelDay = -1;    // день последнего спина колеса

    // Климат и жители. Уровни печи и жилья лежат в buildings
    public float tem
to be continued...

cd ~/stellar-unity/Assets/StellarExile
cat > Scripts/SaveSystem.cs <<'EOF'
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class HeroData
{
    public string name;
    public int level = 1;
    public string rarity;
    public int stars = 1;         // 1..5
    public int shards;            // осколки на звёзды
    public int[] skills = new int[2];   // 0 = Натиск, 1 = Выживание
    public int[] gear = new int[3];     // 0 = оружие, 1 = броня, 2 = модуль
}

[Serializable]
public class GameState
{
    public int reactorLevel = 1;
    public int gold;
    public float scrap;
    public float fuel;
    public float heroXp;
    public int battleRating;
    public List<HeroData> heroes = new List<HeroData>();

    // Уровни: свалка, топливный завод, казарма, лагерь, лаборатория, лазарет, печь, жилой блок
    public int[] buildings = new int[8];
    public int buildIndex = -1;   // что строится, -1 = очередь свободна
    public long buildEndUnix;

    public int troops;            // старое поле первой версии армии, мигрирует в troopCounts[0]
    public int[] troopCounts = new int[3];
    public int[] woundedCounts = new int[3];
    public int trainType;         // какой тип обучается
    public int trainCount;        // сколько солдат обучается, 0 = свободно
    public long trainEndUnix;
    public float healAcc;         // дробная часть лечения

    // Уровни: добыча, оружие, инженерия, медицина
    public int[] research = new int[4];
    public int researchIndex = -1;
    public long researchEndUnix;

    public int govLevel = 1;
    public int govXp;
    public float stamina = 120f;
    public int monsterLevel = 1;  // самая сильная открытая тварь
    public long lastSeenUnix;
    public long wheelDay = -1;    // день последнего спина колеса

    // Климат и жители. Уровни печи и жилья лежат в buildings
    public float temperature;     // температура колонии, °C
    public float heatCover;       // доля тепла от печи за последний тик, 0..1
    public int residents;         // сколько жителей сейчас
    public float growthAcc;       // дробный накопитель роста
    public float goldAcc;         // дробный накопитель золота от жителей
    public float coldAcc;         // дробный накопитель смертей от мороза
    public float oxygen = 1f;     // кислород 0..1, блок 6
    public float sanity = 1f;     // рассудок 0..1, блок 7
}

public static class SaveSystem
{
    static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static GameState Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var s = JsonUtility.FromJson<GameState>(File.ReadAllText(FilePath)) ?? new GameState();
                Migrate(s);
                return s;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning(e);
        }
        return new GameState();
    }

    public static void Save(GameState state)
    {
        try
        {
            state.lastSeenUnix = GameRules.Now;
            File.WriteAllText(FilePath, JsonUtility.ToJson(state));
        }
        catch (Exception e)
        {
            Debug.LogWarning(e);
        }
    }

    // Перенос старых сохранений: одиночное поле troops переходит в первый тип армии
    static void Migrate(GameState s)
    {
        if (s.troopCounts == null || s.troopCounts.Length < 3) s.troopCounts = new int[3];
        if (s.woundedCounts == null || s.woundedCounts.Length < 3) s.woundedCounts = new int[3];

        if (s.troops > 0)
        {
            s.troopCounts[0] += s.troops;
            s.troops = 0;
        }
    }
}
