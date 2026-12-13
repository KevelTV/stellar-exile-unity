package com.stellar.exile.ui.components

import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.size
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.unit.dp

@Composable
fun IconFuel(modifier: Modifier = Modifier, color: Color = Color.Yellow) {
    Canvas(modifier = modifier.size(24.dp)) {
        val path = Path().apply {
            moveTo(size.width / 2, 0f)
            lineTo(size.width, size.height / 2)
            lineTo(size.width / 2, size.height)
            lineTo(0f, size.height / 2)
            close()
        }
        drawPath(path, color, style = Stroke(width = 3f))
    }
}

@Composable
fun IconScrap(modifier: Modifier = Modifier, color: Color = Color.LightGray) {
    Canvas(modifier = modifier.size(24.dp)) {
        drawCircle(color, radius = size.width / 2, style = Stroke(width = 3f))
        drawLine(color, Offset(0f, size.height / 2), Offset(size.width, size.height / 2), strokeWidth = 3f)
    }
}

@Composable
fun IconOxygen(modifier: Modifier = Modifier, color: Color = Color.Cyan) {
    Canvas(modifier = modifier.size(24.dp)) {
        drawCircle(color, radius = size.width / 3, style = Stroke(width = 3f))
        drawCircle(color, radius = size.width / 6, style = Stroke(width = 3f))
    }
}
