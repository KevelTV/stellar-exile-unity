package com.stellar.exile.utils

import android.content.Context
import android.media.AudioManager
import android.media.ToneGenerator
import android.os.Build
import android.os.VibrationEffect
import android.os.Vibrator
import android.os.VibratorManager

object FeedbackManager {
    private var toneGen: ToneGenerator? = null

    fun playSound(context: Context, type: Int) {
        try {
            if (toneGen == null) toneGen = ToneGenerator(AudioManager.STREAM_MUSIC, 60)
            when (type) {
                0 -> toneGen?.startTone(ToneGenerator.TONE_PROP_BEEP, 50) // Клик
                1 -> toneGen?.startTone(ToneGenerator.TONE_CDMA_ALERT_CALL_GUARD, 100) // Кризис
                2 -> toneGen?.startTone(ToneGenerator.TONE_CDMA_CONFIRM, 150) // Победа
            }
        } catch (e: Exception) { e.printStackTrace() }
    }

    fun vibrate(context: Context, type: Int) {
        try {
            val vibrator = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.S) {
                val manager = context.getSystemService(Context.VIBRATOR_MANAGER_SERVICE) as VibratorManager
                manager.defaultVibrator
            } else {
                @Suppress("DEPRECATION")
                context.getSystemService(Context.VIBRATOR_SERVICE) as Vibrator
            }

            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
                when (type) {
                    0 -> vibrator.vibrate(VibrationEffect.createOneShot(20, VibrationEffect.DEFAULT_AMPLITUDE)) // Легкий
                    1 -> vibrator.vibrate(VibrationEffect.createWaveform(longArrayOf(0, 100, 50, 100), -1)) // Тревога
                    2 -> vibrator.vibrate(VibrationEffect.createOneShot(100, VibrationEffect.DEFAULT_AMPLITUDE)) // Победа
                }
            }
        } catch (e: Exception) { e.printStackTrace() }
    }
}
