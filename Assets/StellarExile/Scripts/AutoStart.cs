using UnityEngine;
using UnityEngine.EventSystems;

public static class AutoStart
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Run()
    {
        if (Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        if (Object.FindObjectOfType<GameBootstrap>() == null)
            new GameObject("Game", typeof(GameBootstrap));
    }
}
