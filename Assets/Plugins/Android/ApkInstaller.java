package com.stellar.exile;

import android.app.Activity;
import android.app.PendingIntent;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.content.pm.PackageInfo;
import android.content.pm.PackageInstaller;
import android.net.Uri;
import android.os.Build;
import android.provider.Settings;

import com.unity3d.player.UnityPlayer;

import java.io.File;
import java.io.FileInputStream;
import java.io.InputStream;
import java.io.OutputStream;

// Установка скачанного APK поверх текущей игры без удаления: сохранения и данные остаются.
// Работает через системный PackageInstaller: Android сам покажет окно «Обновить?».
// Вызывается из AppUpdater.cs. Результат возвращается в Unity через UnitySendMessage
public final class ApkInstaller {
    private static final String ACTION = "com.stellar.exile.INSTALL_RESULT";
    private static final String UNITY_OBJECT = "AppUpdater";
    private static boolean receiverRegistered;

    private ApkInstaller() {
    }

    // Номер сборки установленной игры (versionCode): по нему решаем, есть ли обновление
    public static int versionCode(Activity activity) {
        try {
            PackageInfo info = activity.getPackageManager().getPackageInfo(activity.getPackageName(), 0);
            return (int) info.getLongVersionCode();
        } catch (Exception e) {
            return 0;
        }
    }

    // Разрешил ли пользователь этой игре устанавливать приложения
    public static boolean canInstall(Activity activity) {
        return activity.getPackageManager().canRequestPackageInstalls();
    }

    // Открывает системную страницу, где нужно включить «Установка из этого источника»
    public static void openInstallSettings(Activity activity) {
        Intent intent = new Intent(Settings.ACTION_MANAGE_UNKNOWN_APP_SOURCES,
                Uri.parse("package:" + activity.getPackageName()));
        intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
        activity.startActivity(intent);
    }

    // Запускает установку файла. Копирование идёт в отдельном потоке, чтобы игра не зависала
    public static void install(final Activity activity, final String path) {
        final Context context = activity.getApplicationContext();
        registerReceiver(context);
        new Thread(new Runnable() {
            @Override
            public void run() {
                try {
                    installSession(context, path);
                } catch (Throwable t) {
                    report("ERROR:" + t.getMessage());
                }
            }
        }).start();
    }

    private static void installSession(Context context, String path) throws Exception {
        File apk = new File(path);
        PackageInstaller installer = context.getPackageManager().getPackageInstaller();
        PackageInstaller.SessionParams params =
                new PackageInstaller.SessionParams(PackageInstaller.SessionParams.MODE_FULL_INSTALL);
        params.setSize(apk.length());
        int sessionId = installer.createSession(params);
        PackageInstaller.Session session = installer.openSession(sessionId);
        try {
            InputStream in = new FileInputStream(apk);
            OutputStream out = session.openWrite("stellar.apk", 0, apk.length());
            try {
                byte[] buffer = new byte[65536];
                int n;
                while ((n = in.read(buffer)) > 0) {
                    out.write(buffer, 0, n);
                }
                session.fsync(out);
            } finally {
                in.close();
                out.close();
            }
            Intent intent = new Intent(ACTION).setPackage(context.getPackageName());
            // С Android 12 нужен флаг изменяемости: система дописывает в Intent статус установки
            int flags = PendingIntent.FLAG_UPDATE_CURRENT | (Build.VERSION.SDK_INT >= 31 ? 0x02000000 : 0);
            PendingIntent pending = PendingIntent.getBroadcast(context, sessionId, intent, flags);
            session.commit(pending.getIntentSender());
        } catch (Exception e) {
            session.abandon();
            throw e;
        } finally {
            session.close();
        }
    }

    // Получатель результата установки: подтверждение у пользователя, успех или ошибка
    private static synchronized void registerReceiver(Context context) {
        if (receiverRegistered) {
            return;
        }
        BroadcastReceiver receiver = new BroadcastReceiver() {
            @Override
            public void onReceive(Context ctx, Intent intent) {
                int status = intent.getIntExtra(PackageInstaller.EXTRA_STATUS, PackageInstaller.STATUS_FAILURE);
                if (status == PackageInstaller.STATUS_PENDING_USER_ACTION) {
                    Intent confirm = intent.getParcelableExtra(Intent.EXTRA_INTENT);
                    if (confirm != null) {
                        confirm.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
                        ctx.startActivity(confirm);
                    }
                    report("PENDING");
                } else if (status == PackageInstaller.STATUS_SUCCESS) {
                    report("SUCCESS");
                } else {
                    report("ERROR:" + intent.getStringExtra(PackageInstaller.EXTRA_STATUS_MESSAGE));
                }
            }
        };
        IntentFilter filter = new IntentFilter(ACTION);
        if (Build.VERSION.SDK_INT >= 33) {
            context.registerReceiver(receiver, filter, 4); // 4 = RECEIVER_NOT_EXPORTED
        } else {
            context.registerReceiver(receiver, filter);
        }
        receiverRegistered = true;
    }

    private static void report(String message) {
        UnityPlayer.UnitySendMessage(UNITY_OBJECT, "OnInstallResult", message == null ? "ERROR:" : message);
    }
}
