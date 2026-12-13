using UnityEngine;

public static class Haptics
{
#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaObject vibrator;
#endif

    public static void Tick(long ms = 15)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            if (vibrator == null)
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                    vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            }
            vibrator.Call("vibrate", ms);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning(e);
        }
#endif
    }

#if UNITY_ANDROID || UNITY_IOS
    // Не вызывается. Нужен, чтобы Unity добавил разрешение VIBRATE в манифест
    static void PermissionStub() => Handheld.Vibrate();
#endif
}
