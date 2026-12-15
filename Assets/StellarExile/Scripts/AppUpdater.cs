using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Networking;

// Обновление самой игры (APK) изнутри: игра сверяет свой номер сборки с файлом latest.json
// на GitHub Releases, скачивает новый APK, проверяет контрольную сумму и просит Android
// установить его поверх текущей. Сохранения и данные при этом остаются.
// Требования: APK подписан одним и тем же ключом, а номер сборки (versionCode) растёт: это делает CI.
// GameObject обязан называться "AppUpdater": по этому имени Java присылает результат установки
public class AppUpdater : MonoBehaviour
{
    // Адрес индекса обновлений. Основной репозиторий приватный, поэтому релизы лежат в публичном.
    // Файл latest.json живёт в релизе с постоянным тегом stellar-latest: его CI перезаписывает каждой сборкой
    public const string IndexUrl = "https://github.com/KevelTV/dealervpn-releases/releases/download/stellar-latest/latest.json";

    const float AutoCheckHours = 6f;          // как часто проверять само при запуске
    const string LastCheckKey = "upd_last_check";

    public enum State { Idle, Checking, Available, Downloading, Ready, NeedPermission, Installing, UpToDate, Error }

    // Содержимое latest.json
    [Serializable]
    public class Info
    {
        public int versionCode;       // растущий номер сборки
        public string versionName;    // для показа игроку, например 0.1.12
        public string url;            // ссылка на APK
        public string sha256;         // контрольная сумма APK
        public long size;             // размер в байтах
        public string notes;          // что нового
        public int minVersionCode;    // версии ниже этой обязаны обновиться
    }

    public State Current { get; private set; }
    public Info Latest { get; private set; }
    public float Progress { get; private set; }
    public string Message { get; private set; }
    public int InstalledCode { get; private set; }

    public bool HasUpdate => Latest != null && Latest.versionCode > InstalledCode;
    public bool Mandatory => Latest != null && InstalledCode < Latest.minVersionCode;

    public event Action Changed;
    public event Action BeforeInstall;   // последний шанс сохранить игру

    string apkPath;

    void Awake()
    {
        InstalledCode = ReadInstalledCode();
    }

    void Start()
    {
        CleanOldFiles();
        // Само проверяем не чаще раза в несколько часов и только на телефоне
        if (InstalledCode > 0 && HoursSinceLastCheck() >= AutoCheckHours) Check(false);
    }

    void OnApplicationFocus(bool focus)
    {
        // Вернулся из настроек с включённым разрешением: продолжаем установку сам
        if (focus && Current == State.NeedPermission && CanInstall()) Install();
    }

    // ---------------------------------------------------------------- проверка

    public void Check(bool manual)
    {
        if (Current == State.Checking || Current == State.Downloading || Current == State.Installing) return;
        if (InstalledCode <= 0)
        {
            if (manual) Fail("Обновления работают только в установленной версии на Android");
            return;
        }
        StartCoroutine(CheckRoutine(manual));
    }

    IEnumerator CheckRoutine(bool manual)
    {
        Set(State.Checking);
        PlayerPrefs.SetString(LastCheckKey, DateTime.UtcNow.Ticks.ToString());

        using (var req = UnityWebRequest.Get(IndexUrl))
        {
            req.timeout = 12;
            req.SetRequestHeader("Cache-Control", "no-cache");
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                if (manual) Fail("Нет связи с сервером обновлений"); else Set(State.Idle);
                yield break;
            }

            Info info = null;
            try { info = JsonUtility.FromJson<Info>(req.downloadHandler.text); }
            catch (Exception) { }

            if (info == null || info.versionCode <= 0 || string.IsNullOrEmpty(info.url))
            {
                if (manual) Fail("Сервер обновлений вернул непонятный ответ"); else Set(State.Idle);
                yield break;
            }

            Latest = info;
            if (info.versionCode > InstalledCode)
            {
                Set(State.Available);
            }
            else
            {
                Set(manual ? State.UpToDate : State.Idle);
                if (manual) Set(State.Idle);
            }
        }
    }

    // ---------------------------------------------------------------- скачивание

    public void StartDownload()
    {
        if (Latest == null || (Current != State.Available && Current != State.Error)) return;
        StartCoroutine(DownloadRoutine());
    }

    IEnumerator DownloadRoutine()
    {
        Set(State.Downloading);
        Progress = 0f;

        string dir = UpdateDir();
        Directory.CreateDirectory(dir);
        apkPath = Path.Combine(dir, "stellar_" + Latest.versionCode + ".apk");

        // Файл мог остаться от прошлой попытки
        if (File.Exists(apkPath) && Verify(apkPath))
        {
            Set(State.Ready);
            yield break;
        }

        using (var req = new UnityWebRequest(Latest.url, UnityWebRequest.kHttpVerbGET))
        {
            req.downloadHandler = new DownloadHandlerFile(apkPath) { removeFileOnAbort = true };
            var op = req.SendWebRequest();
            while (!op.isDone)
            {
                Progress = req.downloadProgress;
                Changed?.Invoke();
                yield return null;
            }
            if (req.result != UnityWebRequest.Result.Success)
            {
                Fail("Не удалось скачать обновление: " + req.error);
                yield break;
            }
        }

        if (!Verify(apkPath))
        {
            try { File.Delete(apkPath); } catch (Exception) { }
            Fail("Файл повреждён при скачивании. Попробуй ещё раз");
            yield break;
        }
        Progress = 1f;
        Set(State.Ready);
    }

    // Размер и контрольная сумма должны совпасть с latest.json
    bool Verify(string path)
    {
        try
        {
            if (Latest.size > 0 && new FileInfo(path).Length != Latest.size) return false;
            if (string.IsNullOrEmpty(Latest.sha256)) return true;
            using (var fs = File.OpenRead(path))
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(fs);
                var sb = new System.Text.StringBuilder(hash.Length * 2);
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString().Equals(Latest.sha256.Trim(), StringComparison.OrdinalIgnoreCase);
            }
        }
        catch (Exception) { return false; }
    }

    // ---------------------------------------------------------------- установка

    public void Install()
    {
        if (Current != State.Ready && Current != State.NeedPermission) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var installer = new AndroidJavaClass("com.stellar.exile.ApkInstaller"))
            {
                if (!installer.CallStatic<bool>("canInstall", activity))
                {
                    // Android просит разрешить установку из этого приложения один раз
                    installer.CallStatic("openInstallSettings", activity);
                    Set(State.NeedPermission);
                    return;
                }
                BeforeInstall?.Invoke();
                Message = "Подтверди установку в системном окне";
                Set(State.Installing);
                installer.CallStatic("install", activity, apkPath);
            }
        }
        catch (Exception e)
        {
            Fail("Не удалось запустить установку: " + e.Message);
        }
#else
        Fail("Установка работает только на Android");
#endif
    }

    // Java сообщает о ходе установки
    public void OnInstallResult(string msg)
    {
        if (msg == "PENDING" || msg == "SUCCESS")
        {
            Message = "Подтверди установку в системном окне";
            Set(State.Installing);
        }
        else if (msg.Contains("ABORTED"))
        {
            Message = "Установка отменена";
            Set(State.Ready);
        }
        else
        {
            Fail("Установка не удалась: " + msg.Replace("ERROR:", "").Trim());
        }
    }

    public void Retry()
    {
        if (Current != State.Error) return;
        if (Latest != null && !string.IsNullOrEmpty(apkPath) && File.Exists(apkPath)) Set(State.Ready);
        else if (Latest != null) { Set(State.Available); StartDownload(); }
        else Check(true);
    }

    // Закрыть окно. Обязательное обновление закрыть нельзя
    public void Dismiss()
    {
        if (Mandatory && Current != State.Error) return;
        Set(State.Idle);
    }

    // ---------------------------------------------------------------- служебное

    void Set(State s)
    {
        Current = s;
        Changed?.Invoke();
    }

    void Fail(string message)
    {
        Message = message;
        Set(State.Error);
    }

    static string UpdateDir() => Path.Combine(Application.persistentDataPath, "update");

    // Старые скачанные APK уже не нужны, когда игра обновилась
    void CleanOldFiles()
    {
        try
        {
            string dir = UpdateDir();
            if (!Directory.Exists(dir)) return;
            foreach (var f in Directory.GetFiles(dir, "stellar_*.apk"))
            {
                string name = Path.GetFileNameWithoutExtension(f).Replace("stellar_", "");
                if (!int.TryParse(name, out int code) || code <= InstalledCode) File.Delete(f);
            }
        }
        catch (Exception) { }
    }

    static float HoursSinceLastCheck()
    {
        if (!long.TryParse(PlayerPrefs.GetString(LastCheckKey, "0"), out long ticks) || ticks <= 0) return float.MaxValue;
        return (float)(DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc)).TotalHours;
    }

    static bool CanInstall()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var installer = new AndroidJavaClass("com.stellar.exile.ApkInstaller"))
                return installer.CallStatic<bool>("canInstall", activity);
        }
        catch (Exception) { return false; }
#else
        return false;
#endif
    }

    static int ReadInstalledCode()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var installer = new AndroidJavaClass("com.stellar.exile.ApkInstaller"))
                return installer.CallStatic<int>("versionCode", activity);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Не удалось узнать номер сборки: " + e.Message);
            return 0;
        }
#else
        return 0;
#endif
    }
}
