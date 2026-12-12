package com.stellar.exile.ui.components

import androidx.compose.animation.core.Animatable
import androidx.compose.animation.core.tween
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.offset
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.remember
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

@Composable
fun FloatingDamageText(damage: Int, trigger: Int) {
    if (trigger == 0) return
    
    val yOffset = remember { Animatable(0f) }
    val alpha = remember { Animatable(1f) }

    LaunchedEffect(trigger) {
        yOffset.snapTo(0f)
        alpha.snapTo(1f)
        yOffset.animateTo(-100f, tween(800))
        alpha.animateTo(0f, tween(800))
    }

    Box(modifier = Modifier.offset(y = yOffset.value.dp)) {
        Text(
            text = "-$damage",
            color = Color.Red.copy(alpha = alpha.value),
            fontSize = 28.sp,
            fontWeight = FontWeight.Bold
        )
    }
}
