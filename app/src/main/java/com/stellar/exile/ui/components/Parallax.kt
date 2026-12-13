package com.stellar.exile.ui.components

import androidx.compose.animation.core.animateFloatAsState
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.LocalConfiguration
import androidx.compose.ui.unit.dp

@Composable
fun ParallaxBackground(content: @Composable () -> Unit) {
    // В реальной игре тут был бы акселерометр, но для Compose-превью
    // мы просто сделаем статичный градиент, имитирующий глубину.
    val gradient = Brush.verticalGradient(
        colors = listOf(Color(0xFF0F111A), Color(0xFF1A1D29), Color(0xFF0A0C10))
    )

    Box(modifier = Modifier.fillMaxSize().background(gradient)) {
        content()
    }
}
