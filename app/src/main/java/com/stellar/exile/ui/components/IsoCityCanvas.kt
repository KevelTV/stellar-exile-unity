package com.stellar.exile.ui.components

import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.unit.dp

@Composable
fun IsoCityCanvas(modules: Int, skin: Int, onClick: () -> Unit) {
    // Цвета в зависимости от скина
    val roofColor = when(skin) {
        1 -> Color(0xFFE91E63) // Неон
        2 -> Color(0xFFFFD54F) // Золото
        else -> Color(0xFF00E5FF) // Стандарт
    }
    val leftWallColor = when(skin) {
        1 -> Color(0xFF880E4F)
        2 -> Color(0xFFFF8F00)
        else -> Color(0xFF1E88E5)
    }
    val rightWallColor = when(skin) {
        1 -> Color(0xFFAD1457)
        2 -> Color(0xFFFFB300)
        else -> Color(0xFF1565C0)
    }

    Canvas(modifier = Modifier.fillMaxWidth().height(180.dp).background(Color(0xFF0B0E14), RoundedCornerShape(12.dp)).clickable { onClick() }) {
        val startX = size.width / 2
        val startY = size.height / 2 - 20.dp.toPx()
        val tileWidth = 40.dp.toPx()
        val tileHeight = 20.dp.toPx()
        val buildingHeight = 30.dp.toPx()

        var count = 0
        for (row in 0 until 3) {
            for (col in 0 until 3) {
                if (count >= modules) break
                val x = startX + (col - row) * tileWidth / 2f
                val y = startY + (col + row) * tileHeight / 2f

                // Стены
                val leftWallPath = Path().apply {
                    moveTo(x - tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x - tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(leftWallPath, leftWallColor)

                val rightWallPath = Path().apply {
                    moveTo(x + tileWidth / 2, y + tileHeight)
                    lineTo(x, y + tileHeight * 1.5f)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x + tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(rightWallPath, rightWallColor)

                // Крыша
                val roofPath = Path().apply {
                    moveTo(x, y + tileHeight * 0.5f - buildingHeight)
                    lineTo(x + tileWidth / 2, y + tileHeight - buildingHeight)
                    lineTo(x, y + tileHeight * 1.5f - buildingHeight)
                    lineTo(x - tileWidth / 2, y + tileHeight - buildingHeight)
                    close()
                }
                drawPath(roofPath, roofColor)

                count++
            }
        }
    }
}
