package com.stellar.exile.ui.components

import androidx.compose.animation.core.*
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.Color
import kotlin.random.Random

@Composable
fun LiveSpaceBackground(content: @Composable () -> Unit) {
    val infiniteTransition = rememberInfiniteTransition(label = "space_anim")
    
    // Шаг 11: Пульсация туманности
    val nebulaAlpha by infiniteTransition.animateFloat(
        initialValue = 0.1f, targetValue = 0.3f,
        animationSpec = infiniteRepeatable(tween(8000), RepeatMode.Reverse), label = "nebula_alpha"
    )
    // Шаг 12: Мерцание звезд
    val starAlpha by infiniteTransition.animateFloat(
        initialValue = 0.3f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(1500), RepeatMode.Reverse), label = "star_alpha"
    )
    // Шаг 13: Комета (летящая линия)
    val cometProgress by infiniteTransition.animateFloat(
        initialValue = 0f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(5000, easing = LinearEasing), RepeatMode.Restart), label = "comet"
    )

    Box(modifier = Modifier.fillMaxSize().background(Color(0xFF03050A))) {
        Canvas(modifier = Modifier.fillMaxSize()) {
            // Туманность
            drawCircle(
                brush = Brush.radialGradient(colors = listOf(Color(0xFF4A148C).copy(alpha = nebulaAlpha), Color.Transparent), center = Offset(size.width * 0.8f, size.height * 0.2f)),
                radius = size.width * 0.9f, center = Offset(size.width * 0.8f, size.height * 0.2f)
            )
            drawCircle(
                brush = Brush.radialGradient(colors = listOf(Color(0xFF006064).copy(alpha = nebulaAlpha), Color.Transparent), center = Offset(size.width * 0.1f, size.height * 0.8f)),
                radius = size.width * 0.7f, center = Offset(size.width * 0.1f, size.height * 0.8f)
            )
            // Звезды
            for (i in 0..120) {
                val x = Random(i).nextFloat() * size.width
                val y = Random(i + 500).nextFloat() * size.height
                drawCircle(Color.White.copy(alpha = starAlpha), radius = Random(i).nextFloat() * 1.5f + 0.5f, center = Offset(x, y))
            }
            // Комета
            val cometX = size.width * cometProgress
            val cometY = size.height * 0.3f + (cometProgress * 100f)
            drawLine(
                brush = Brush.linearGradient(listOf(Color.Transparent, Color.Cyan)),
                start = Offset(cometX - 50f, cometY - 50f), end = Offset(cometX, cometY),
                strokeWidth = 2f
            )
        }
        content()
    }
}
