using UnityEditor;

[InitializeOnLoad]
static class StellarProjectSetup
{
    static StellarProjectSetup()
    {
        PlayerSettings.companyName = "Stellar";
        PlayerSettings.productName = "Stellar Exile";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.stellar.exile");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        // Иначе Unity вырежет MeshRenderer, BoxCollider и т.п., и CreatePrimitive сломается
        PlayerSettings.stripEngineCode = false;
        // Нужен для проверки и скачивания обновлений игры (AppUpdater)
        PlayerSettings.Android.forceInternetPermission = true;
    }
}
