package com.stellar.exile.ui.components

import androidx.compose.animation.core.Animatable
import androidx.compose.animation.core.LinearOutSlowInEasing
import androidx.compose.animation.core.tween
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.remember
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.unit.dp
import kotlin.math.PI
import kotlin.math.cos
import kotlin.math.sin
import kotlin.random.Random

private class Particle(val angle: Float, val speedDp: Float, val radiusDp: Float)

private const val PARTICLE_COUNT = 15

@Composable
fun ParticleBurst(trigger: Int, center: Offset) {
    val progress = remember { Animatable(1f) }

    LaunchedEffect(trigger) {
        if (trigger == 0) return@LaunchedEffect
        progress.snapTo(0f)
        progress.animateTo(1f, tween(1000, easing = LinearOutSlowInEasing))
    }

    // Каждый взрыв немного отличается от предыдущего
    val particles = remember(trigger) {
        val rnd = Random(trigger)
        List(PARTICLE_COUNT) { i ->
            Particle(
                angle = (i.toFloat() / PARTICLE_COUNT) * 2f * PI.toFloat() + rnd.nextFloat() * 0.4f,
                speedDp = rnd.nextFloat() * 50f + 20f,
                radiusDp = rnd.nextFloat() * 1.5f + 1f
            )
        }
    }

    Canvas(modifier = Modifier.fillMaxSize()) {
        val t = progress.value
        if (t >= 1f) return@Canvas
        for (p in particles) {
            val dist = p.speedDp.dp.toPx() * t
            drawCircle(
                color = Color(0xFFFFD54F).copy(alpha = 1f - t),
                radius = p.radiusDp.dp.toPx(),
                center = Offset(center.x + cos(p.angle) * dist, center.y + sin(p.angle) * dist)
            )
        }
    }
}
