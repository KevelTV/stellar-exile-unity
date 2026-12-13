package com.stellar.exile.ui.components

import androidx.compose.animation.core.*
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.geometry.Size
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.unit.dp

@Composable
fun BossPortrait(bossIndex: Int) {
    val infiniteTransition = rememberInfiniteTransition(label = "eye")
    val eyeShift by infiniteTransition.animateFloat(
        initialValue = -5f, targetValue = 5f,
        animationSpec = infiniteRepeatable(tween(1500), RepeatMode.Reverse), label = "shift"
    )

    Canvas(modifier = Modifier.fillMaxWidth().height(120.dp)) {
        val centerX = size.width / 2
        val centerY = size.height / 2

        // Рисуем тело (щупальца)
        val bodyColor = when(bossIndex) {
            0 -> Color(0xFF8E24AA)
            1 -> Color(0xFFD32F2F)
            else -> Color(0xFF00897B)
        }
        
        val bodyPath = Path().apply {
            moveTo(centerX, centerY - 40f)
            lineTo(centerX + 60f, centerY + 40f)
            lineTo(centerX - 60f, centerY + 40f)
            close()
        }
        drawPath(bodyPath, bodyColor)

        // Глаза (с анимацией)
        drawCircle(Color.Red, radius = 8f, center = Offset(centerX - 20f + eyeShift, centerY - 10f))
        drawCircle(Color.Red, radius = 8f, center = Offset(centerX + 20f + eyeShift, centerY - 10f))
        
        // Свечение
        drawCircle(
            color = Color.White.copy(alpha = 0.2f),
            radius = 30f,
            center = Offset(centerX, centerY - 10f)
        )
    }
}
