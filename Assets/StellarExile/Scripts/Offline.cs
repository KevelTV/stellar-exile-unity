using UnityEngine;

// Догоняет мир за время отсутствия шагами по минуте. На каждом шаге время суток своё
public static class Offline
{
    const long MaxSeconds = 8 * 3600;
    const int StepSeconds = 60;

    public static float Catch(GameState s)
    {
        long now = GameRules.Now;
        if (s.lastSeenUnix <= 0)
        {
            s.lastSeenUnix = now;
            return 0f;
        }

        long from = System.Math.Max(s.lastSeenUnix, now - MaxSeconds);
        float before = s.scrap;

        try
        {
            long t = from;
            while (t < now)
            {
                int step = (int)System.Math.Min(StepSeconds, now - t);
                t += step;
                DayCycle.ClockUnix = t;
                GameRules.Tick(s, step);
            }
        }
        finally
        {
            DayCycle.ClockUnix = 0;   // дальше снова реальное время
        }

        s.lastSeenUnix = now;
        return s.scrap - before;
    }
}
