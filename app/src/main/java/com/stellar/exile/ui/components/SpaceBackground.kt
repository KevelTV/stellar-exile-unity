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
fun SpaceBackground(content: @Composable () -> Unit) {
    val infiniteTransition = rememberInfiniteTransition(label = "space")
    
    // Медленное движение туманности
    val nebulaShift by infiniteTransition.animateFloat(
        initialValue = 0f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(10000, easing = LinearEasing), RepeatMode.Reverse),
        label = "nebula"
    )
    
    // Мерцание звезд
    val starAlpha by infiniteTransition.animateFloat(
        initialValue = 0.3f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(2000), RepeatMode.Reverse),
        label = "stars"
    )

    Box(modifier = Modifier.fillMaxSize().background(Color(0xFF05070A))) {
        Canvas(modifier = Modifier.fillMaxSize()) {
            // Туманность
            drawCircle(
                brush = Brush.radialGradient(
                    colors = listOf(Color(0xFF1A237E).copy(alpha = 0.3f), Color.Transparent),
                    center = Offset(size.width * 0.8f, size.height * 0.2f)
                ),
                radius = size.width * (0.8f + nebulaShift * 0.2f),
                center = Offset(size.width * 0.8f, size.height * 0.2f)
            )
            // Звезды
            for (i in 0..100) {
                val x = Random(i).nextFloat() * size.width
                val y = Random(i + 100).nextFloat() * size.height
                drawCircle(Color.White.copy(alpha = starAlpha), radius = Random(i).nextFloat() * 2f + 0.5f, center = Offset(x, y))
            }
        }
        content()
    }
}
