package com.stellar.exile.ui.components

import androidx.compose.animation.animateColorAsState
import androidx.compose.animation.core.*
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.unit.dp

@Composable
fun ReactorCoreVisual(level: Int) {
    val infiniteTransition = rememberInfiniteTransition(label = "reactor_pulse")
    val pulse by infiniteTransition.animateFloat(
        initialValue = 0.8f, targetValue = 1.1f,
        animationSpec = infiniteRepeatable(tween(1500, easing = FastOutSlowInEasing), RepeatMode.Reverse),
        label = "pulse"
    )

    val targetColor = when {
        level < 5 -> Color(0xFF00E5FF)
        level < 10 -> Color(0xFF00BCD4)
        level < 15 -> Color(0xFFE040FB)
        else -> Color(0xFFFF5252)
    }
    val coreColor by animateColorAsState(targetColor, tween(800), label = "core_color")

    Canvas(modifier = Modifier.fillMaxWidth().height(180.dp)) {
        val center = Offset(size.width / 2, size.height / 2)
        val glowRadius = size.height * 0.45f * pulse

        // Внешнее свечение
        drawCircle(
            brush = Brush.radialGradient(
                colors = listOf(coreColor.copy(alpha = 0.5f), Color.Transparent),
                center = center,
                radius = glowRadius
            ),
            radius = glowRadius,
            center = center
        )

        // Ядро
        drawCircle(color = coreColor, radius = size.height * 0.25f * pulse, center = center)

        // Блик
        drawCircle(color = Color.White.copy(alpha = 0.8f), radius = size.height * 0.1f, center = center)
    }
}
