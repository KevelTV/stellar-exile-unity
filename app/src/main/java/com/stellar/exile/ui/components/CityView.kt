package com.stellar.exile.ui.components

import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.geometry.Size
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.unit.dp

@Composable
fun CityView(reactorLevel: Int) {
    Canvas(modifier = Modifier.fillMaxWidth().height(180.dp).background(Color(0xFF0B0E14), RoundedCornerShape(12.dp))) {
        val startX = size.width / 2
        val startY = size.height / 2
        val tileWidth = 40.dp.toPx()
        val tileHeight = 20.dp.toPx()
        val buildingHeight = (20 + reactorLevel * 5).dp.toPx() // Купола растут с уровнем

        // Рисуем 3x3 сетки куполов
        for (row in 0 until 3) {
            for (col in 0 until 3) {
                val x = startX + (col - row) * tileWidth / 2f
                val y = startY + (col + row) * tileHeight / 2f

                // Левая стена
                val leftWall = Path().apply {
                    moveTo(x - tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x - tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(leftWall, Color(0xFF1E88E5))

                // Правая стена
                val rightWall = Path().apply {
                    moveTo(x + tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x + tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(rightWall, Color(0xFF1565C0))

                // Крыша-купол
                val roof = Path().apply {
                    moveTo(x, y + tileHeight * 0.5f - buildingHeight)
                    lineTo(x + tileWidth / 2, y + tileHeight - buildingHeight)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x - tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(roof, Color(0xFF00E5FF))

                // Окно
                drawCircle(
                    color = Color(0xFFFFD54F),
                    radius = 3.dp.toPx(),
                    center = Offset(x, y + tileHeight * 0.75f - buildingHeight / 2)
                )
            }
        }
    }
}
