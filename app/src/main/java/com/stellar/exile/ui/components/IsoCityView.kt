package com.stellar.exile.ui.components

import androidx.compose.animation.core.*
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.remember
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.unit.dp
import kotlin.math.PI
import kotlin.math.cos
import kotlin.math.sin

@Composable
fun IsoCityView(reactorLevel: Int) {
    val infiniteTransition = rememberInfiniteTransition(label = "city_drones")
    val droneAngle by infiniteTransition.animateFloat(
        initialValue = 0f, targetValue = 2f * PI.toFloat(),
        animationSpec = infiniteRepeatable(tween(10000, easing = LinearEasing), RepeatMode.Restart),
        label = "drone_angle"
    )
    val windowPulse by infiniteTransition.animateFloat(
        initialValue = 0.3f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(2000), RepeatMode.Reverse),
        label = "window_pulse"
    )

    // Плитки от дальних к ближним
    val tiles = remember {
        (-1..1).flatMap { row -> (-1..1).map { col -> row to col } }
            .filterNot { (row, col) -> row == 0 && col == 0 }
            .sortedBy { (row, col) -> row + col }
    }
    val path = remember { Path() }

    Canvas(
        modifier = Modifier
            .fillMaxWidth()
            .height(180.dp)
            .clip(RoundedCornerShape(16.dp))
            .background(Color(0xFF0A0F18))
    ) {
        val centerX = size.width / 2
        val centerY = size.height / 2 + 8.dp.toPx()
        val tileWidth = 50.dp.toPx()
        val tileHeight = 25.dp.toPx()
        val buildingHeight = (20 + reactorLevel * 5).coerceAtMost(80).dp.toPx()

        fun quad(a: Offset, b: Offset, c: Offset, d: Offset, color: Color) {
            path.reset()
            path.moveTo(a.x, a.y)
            path.lineTo(b.x, b.y)
            path.lineTo(c.x, c.y)
            path.lineTo(d.x, d.y)
            path.close()
            drawPath(path, color)
        }

        val droneX = centerX + cos(droneAngle) * 45.dp.toPx()
        val droneY = centerY - 15.dp.toPx() + sin(droneAngle) * 22.dp.toPx()
        val droneBehind = sin(droneAngle) < 0f

        fun drawDrone() {
            drawCircle(Color(0xFFFF5252).copy(alpha = 0.3f), radius = 4.dp.toPx(), center = Offset(droneX, droneY))
            drawCircle(Color(0xFFFF5252), radius = 2.dp.toPx(), center = Offset(droneX, droneY))
        }

        if (droneBehind) drawDrone()

        for ((row, col) in tiles) {
            val x = centerX + (col - row) * tileWidth / 2f
            val y = centerY + (col + row) * tileHeight / 2f

            val leftBottom = Offset(x - tileWidth / 2, y + tileHeight)
            val midBottom = Offset(x, y + tileHeight * 1.5f)
            val rightBottom = Offset(x + tileWidth / 2, y + tileHeight)
            val up = Offset(0f, buildingHeight)

            // Левая стена
            quad(leftBottom, midBottom, midBottom - up, leftBottom - up, Color(0xFF1565C0))
            // Правая стена
            quad(rightBottom, midBottom, midBottom - up, rightBottom - up, Color(0xFF0D47A1))
            // Крыша
            quad(
                Offset(x, y + tileHeight * 0.5f) - up,
                rightBottom - up,
                midBottom - up,
                leftBottom - up,
                Color(0xFF00E5FF).copy(alpha = 0.8f)
            )

            // Окна по центру каждой грани
            val windowColor = Color(0xFFFFD54F).copy(alpha = windowPulse)
            val windowY = y + tileHeight * 1.25f - buildingHeight / 2
            drawCircle(windowColor, radius = 3.dp.toPx(), center = Offset(x - tileWidth / 4, windowY))
            drawCircle(windowColor, radius = 3.dp.toPx(), center = Offset(x + tileWidth / 4, windowY))
        }

        if (!droneBehind) drawDrone()
    }
}
