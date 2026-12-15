#if UNITY_ANDROID
using System.IO;
using UnityEngine;
using UnityEditor.Android;

// Добавляет в манифест разрешение REQUEST_INSTALL_PACKAGES: без него игра не сможет
// просить Android установить скачанное обновление (см. Assets/Plugins/Android/ApkInstaller.java)
public class AndroidUpdaterManifest : IPostGenerateGradleAndroidProject
{
    const string Permission = "<uses-permission android:name=\"android.permission.REQUEST_INSTALL_PACKAGES\" />";

    public int callbackOrder => 100;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string manifest = Path.Combine(path, "src", "main", "AndroidManifest.xml");
        if (!File.Exists(manifest))
        {
            Debug.LogWarning("AndroidUpdaterManifest: не найден " + manifest);
            return;
        }

        string text = File.ReadAllText(manifest);
        if (text.Contains("REQUEST_INSTALL_PACKAGES")) return;

        int app = text.IndexOf("<application", System.StringComparison.Ordinal);
        if (app < 0)
        {
            Debug.LogWarning("AndroidUpdaterManifest: в манифесте нет <application>");
            return;
        }
        File.WriteAllText(manifest, text.Insert(app, Permission + "\n    "));
    }
}
#endif
