package com.stellar.exile.ui.components

import androidx.compose.animation.core.Animatable
import androidx.compose.animation.core.tween
import androidx.compose.foundation.layout.Box
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.remember
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.graphicsLayer
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.launch
import kotlin.random.Random

@Composable
fun ScreenShake(trigger: Int, content: @Composable () -> Unit) {
    // Смещения в dp, в пиксели переводим при отрисовке
    val offsetX = remember { Animatable(0f) }
    val offsetY = remember { Animatable(0f) }

    LaunchedEffect(trigger) {
        if (trigger == 0) return@LaunchedEffect
        repeat(4) { i ->
            val strength = 6f * (1f - i / 4f)
            coroutineScope {
                launch { offsetX.animateTo((Random.nextFloat() * 2f - 1f) * strength, tween(40)) }
                launch { offsetY.animateTo((Random.nextFloat() * 2f - 1f) * strength, tween(40)) }
            }
        }
        coroutineScope {
            launch { offsetX.animateTo(0f, tween(60)) }
            launch { offsetY.animateTo(0f, tween(60)) }
        }
    }

    Box(
        modifier = Modifier.graphicsLayer {
            translationX = offsetX.value * density
            translationY = offsetY.value * density
        }
    ) {
        content()
    }
}
