using UnityEngine;

// Единая система состояний: кислород, энергия и рассудок.
// Эффекты читают только Current и не лезут в GameRules напрямую
public enum VitalLevel { Ok, Warning, Critical }

// Снимок показателей. Это структура, поэтому чтение не создаёт мусора
public struct Vitals
{
    public float Oxygen;         // 0..1
    public float Energy;         // 0..1: какую долю нужд покрывает генератор
    public float Sanity;         // 0..1
    public VitalLevel OxygenLevel;
    public VitalLevel EnergyLevel;
    public VitalLevel SanityLevel;
}

public class SurvivalState
{
    // Пороги: ниже Warning — предупреждение, ниже Critical — опасность
    public const float O2Warning = 0.4f, O2Critical = 0.2f;
    public const float EnergyWarning = 0.5f, EnergyCritical = 0.2f;
    public const float SanityWarning = 0.5f, SanityCritical = 0.2f;

    public Vitals Current { get; private set; }

    // Пересчёт раз в секунду из GameBootstrap. Все эффекты берут значения отсюда
    public void Refresh(GameState s)
    {
        var v = new Vitals();
        v.Oxygen = Mathf.Clamp01(s.oxygen);
        // Энергия есть, только если стоит генератор. Его покрытие берём из печи
        v.Energy = GameRules.Level(s, GameRules.Furnace) > 0 ? Mathf.Clamp01(s.heatCover) : 0f;
        v.Sanity = Mathf.Clamp01(s.sanity);
        v.OxygenLevel = LevelOf(v.Oxygen, O2Warning, O2Critical);
        v.EnergyLevel = LevelOf(v.Energy, EnergyWarning, EnergyCritical);
        v.SanityLevel = LevelOf(v.Sanity, SanityWarning, SanityCritical);
        Current = v;
    }

    static VitalLevel LevelOf(float x, float warning, float critical) =>
        x < critical ? VitalLevel.Critical : x < warning ? VitalLevel.Warning : VitalLevel.Ok;
}
