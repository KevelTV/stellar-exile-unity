package com.stellar.exile.ui.components

import androidx.compose.animation.core.*
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.unit.dp
import kotlin.math.cos
import kotlin.math.sin

@Composable
fun IsoCityView(reactorLevel: Int) {
    val infiniteTransition = rememberInfiniteTransition(label = "city_drones")
    val droneAngle by infiniteTransition.animateFloat(
        initialValue = 0f, targetValue = 2 * Math.PI.toFloat(),
        animationSpec = infiniteRepeatable(tween(10000, easing = LinearEasing), RepeatMode.Restart), label = "drone_angle"
    )
    val windowPulse by infiniteTransition.animateFloat(
        initialValue = 0.3f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(2000), RepeatMode.Reverse), label = "window_pulse"
    )

    Canvas(modifier = Modifier.fillMaxWidth().height(180.dp).background(Color(0xFF0A0F18), RoundedCornerShape(16.dp))) {
        val centerX = size.width / 2
        val centerY = size.height / 2 + 20f
        val tileWidth = 50.dp.toPx()
        val tileHeight = 25.dp.toPx()
        val buildingHeight = (20 + reactorLevel * 5).dp.toPx()

        for (row in -1..1) {
            for (col in -1..1) {
                if (row == 0 && col == 0) continue
                val x = centerX + (col - row) * tileWidth / 2f
                val y = centerY + (col + row) * tileHeight / 2f
                
                // Левая стена
                val leftWall = Path().apply {
                    moveTo(x - tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x - tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(leftWall, Color(0xFF1565C0))
                
                // Правая стена
                val rightWall = Path().apply {
                    moveTo(x + tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x + tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(rightWall, Color(0xFF0D47A1))
                
                // Крыша
                val roof = Path().apply {
                    moveTo(x, y + tileHeight * 0.5f - buildingHeight)
                    lineTo(x + tileWidth / 2, y + tileHeight - buildingHeight)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x - tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(roof, Color(0xFF00E5FF).copy(alpha = 0.8f))
                
                // Окно
                drawCircle(color = Color(0xFFFFD54F).copy(alpha = windowPulse), radius = 3.dp.toPx(), center = Offset(x, y + tileHeight * 0.75f - buildingHeight / 2))
            }
        }
        
        // Дрон
        val droneRadius = 120f
        val droneX = centerX + cos(droneAngle) * droneRadius
        val droneY = centerY - 40f + sin(droneAngle) * droneRadius * 0.5f
        drawCircle(Color(0xFFFF5252), radius = 4f, center = Offset(droneX, droneY))
        drawCircle(Color(0xFFFF5252).copy(alpha = 0.3f), radius = 8f, center = Offset(droneX, droneY))
    }
}
