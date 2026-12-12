package com.stellar.exile.ui.components

import androidx.compose.animation.core.*
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.geometry.Size
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.unit.dp

@Composable
fun IsoCityCanvas(modules: Int, onClick: () -> Unit) {
    // Анимация пульсации для новых зданий
    val infiniteTransition = rememberInfiniteTransition(label = "pulse")
    val pulse by infiniteTransition.animateFloat(
        initialValue = 0.8f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(1000), RepeatMode.Reverse), label = "pulse"
    )

    Canvas(modifier = Modifier.fillMaxWidth().height(180.dp).background(Color(0xFF0B0E14), RoundedCornerShape(12.dp)).clickable { onClick() }) {
        val startX = size.width / 2
        val startY = size.height / 2 - 20.dp.toPx() // Смещение для изометрии
        val tileWidth = 40.dp.toPx()
        val tileHeight = 20.dp.toPx() // Изометрический скос
        val buildingHeight = 30.dp.toPx()

        var count = 0

        // Рисуем изометрическую сетку 3x3
        for (row in 0 until 3) {
            for (col in 0 until 3) {
                if (count >= modules) break

                // Вычисляем позицию для изометрии
                val x = startX + (col - row) * tileWidth / 2f
                val y = startY + (col + row) * tileHeight / 2f

                // Рисуем тень
                val shadowPath = Path().apply {
                    moveTo(x, y + tileHeight / 2)
                    lineTo(x + tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x - tileWidth / 2, y + tileHeight)
                    close()
                }
                drawPath(shadowPath, Color(0xFF000000).copy(alpha = 0.5f))

                // Рисуем стены (две видимые)
                val leftWallPath = Path().apply {
                    moveTo(x - tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x - tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(leftWallPath, Color(0xFF1E88E5))

                val rightWallPath = Path().apply {
                    moveTo(x + tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x + tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(rightWallPath, Color(0xFF1565C0))

                // Рисуем крышу (купол)
                val roofPath = Path().apply {
                    moveTo(x, y + tileHeight * 0.5f - buildingHeight)
                    lineTo(x + tileWidth / 2, y + tileHeight - buildingHeight)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x - tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(roofPath, Color(0xFF00E5FF))

                // Окна (светятся)
                drawCircle(
                    color = Color(0xFFFFD54F),
                    radius = 2.dp.toPx() * pulse,
                    center = Offset(x - tileWidth / 4, y + tileHeight * 0.75f - buildingHeight / 2)
                )

                count++
            }
        }
    }
}
