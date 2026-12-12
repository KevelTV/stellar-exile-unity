package com.stellar.exile.ui.components

import androidx.compose.animation.core.*
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.offset
import androidx.compose.material3.Text
import androidx.compose.runtime.*
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.toColorInt
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.IntOffset
import androidx.compose.ui.unit.sp
import kotlin.math.roundToInt
import kotlin.random.Random

// Функция для тряски экрана
@Composable
fun ScreenShake(trigger: Int, content: @Composable () -> Unit) {
    val offset = remember { Animatable(Offset.Zero, Offset.VectorConverter) }
    
    LaunchedEffect(trigger) {
        if (trigger > 0) {
            offset.animateTo(
                targetValue = Offset(Random.nextInt(-15, 15).toFloat(), Random.nextInt(-15, 15).toFloat()),
                animationSpec = spring(dampingRatio = Spring.DampingRatioHighBouncy, stiffness = Spring.StiffnessVeryLow)
            )
            offset.animateTo(Offset.Zero)
        }
    }

    Box(modifier = Modifier.offset { IntOffset(offset.value.x.roundToInt(), offset.value.y.roundToInt()) }) {
        content()
    }
}

// Всплывающий урон
@Composable
fun FloatingDamage(damage: Int, trigger: Int) {
    if (trigger == 0) return
    
    val yOffset = remember { Animatable(0f) }
    val alpha = remember { Animatable(1f) }
    val color = if (damage > 500) Color(0xFFFFD54F) else Color.Red // Крит желтый

    LaunchedEffect(trigger) {
        yOffset.snapTo(0f)
        alpha.snapTo(1f)
        // Анимация полета вверх и исчезновения
        yOffset.animateTo(-150f, tween(800))
        alpha.animateTo(0f, tween(800))
    }

    Text(
        text = "-$damage",
        color = color.copy(alpha = alpha.value),
        fontSize = 24.sp,
        fontWeight = FontWeight.Bold,
        modifier = Modifier.offset(y = yOffset.value.dp)
    )
}
