package com.stellar.exile.ui.components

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
        animationSpec = infiniteRepeatable(tween(1500, easing = FastOutSlowInEasing), RepeatMode.Reverse), label = "pulse"
    )

    // Цвет ядра зависит от уровня (от синего к красному)
    val coreColor = when {
        level < 5 -> Color(0xFF00E5FF)
        level < 10 -> Color(0xFF00BCD4)
        level < 15 -> Color(0xFFE040FB)
        else -> Color(0xFFFF5252)
    }

    Canvas(modifier = Modifier.fillMaxWidth().height(180.dp)) {
        val center = Offset(size.width / 2, size.height / 2)
        
        // Внешнее свечение
        drawCircle(
            brush = Brush.radialGradient(
                colors = listOf(coreColor.copy(alpha = 0.3f), Color.Transparent),
                center = center
            ),
            radius = size.height * 0.8f * pulse,
            center = center
        )
        
        // Ядро
        drawCircle(
            color = coreColor,
            radius = size.height * 0.3f * pulse,
            center = center
        )
        
        // Внутреннее белое пятно (блик)
        drawCircle(
            color = Color.White.copy(alpha = 0.8f),
            radius = size.height * 0.1f,
            center = center
        )
    }
}
