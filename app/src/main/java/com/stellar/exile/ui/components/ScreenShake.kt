package com.stellar.exile.ui.components

import androidx.compose.animation.core.Animatable
import androidx.compose.animation.core.tween
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.offset
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.remember
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.launch
import kotlin.random.Random

@Composable
fun ScreenShake(trigger: Int, content: @Composable () -> Unit) {
    val offsetX = remember { Animatable(0f) }
    val offsetY = remember { Animatable(0f) }

    LaunchedEffect(trigger) {
        if (trigger > 0) {
            coroutineScope {
                launch { offsetX.animateTo(Random.nextFloat() * 10f - 5f, tween(50)) ; offsetX.animateTo(0f, tween(50)) }
                launch { offsetY.animateTo(Random.nextFloat() * 10f - 5f, tween(50)) ; offsetY.animateTo(0f, tween(50)) }
            }
        }
    }

    Box(modifier = Modifier.offset(x = offsetX.value.dp, y = offsetY.value.dp)) {
        content()
    }
}
