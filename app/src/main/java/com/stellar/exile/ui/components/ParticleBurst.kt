package com.stellar.exile.ui.components

import androidx.compose.animation.core.*
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import kotlin.math.cos
import kotlin.math.sin
import kotlin.random.Random

@Composable
fun ParticleBurst(trigger: Int, center: Offset) {
    if (trigger == 0) return
    
    val transition = rememberInfiniteTransition(label = "burst")
    // Мы используем одну анимацию для всех частиц, но с разными фазами
    val progress by transition.animateFloat(
        initialValue = 0f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(1000, easing = LinearOutSlowInEasing), RepeatMode.Restart),
        label = "particle_progress"
    )

    Canvas(modifier = Modifier.fillMaxSize()) {
        val particleCount = 15
        for (i in 0 until particleCount) {
            val angle = (i.toFloat() / particleCount) * 2 * Math.PI
            val speed = Random(i).nextFloat() * 150f + 50f
            val x = center.x + cos(angle).toFloat() * speed * progress
            val y = center.y + sin(angle).toFloat() * speed * progress
            val alpha = 1f - progress
            
            drawCircle(
                color = Color(0xFFFFD54F).copy(alpha = alpha),
                radius = Random(i).nextFloat() * 4f + 2f,
                center = Offset(x, y)
            )
        }
    }
}
