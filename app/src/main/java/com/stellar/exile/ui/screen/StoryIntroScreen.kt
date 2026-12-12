package com.stellar.exile.ui.screen

import androidx.compose.animation.core.*
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

@Composable
fun StoryIntroScreen(onStartGame: () -> Unit) {
    val infiniteTransition = rememberInfiniteTransition(label = "pulse")
    val alpha by infiniteTransition.animateFloat(
        initialValue = 0.3f, targetValue = 1f,
        animationSpec = infiniteRepeatable(tween(2000), RepeatMode.Reverse), label = "alpha"
    )

    Box(modifier = Modifier.fillMaxSize().background(Color(0xFF05070A)), contentAlignment = Alignment.Center) {
        // Абстрактная планета на фоне
        Canvas(modifier = Modifier.fillMaxSize()) {
            drawCircle(
                color = Color(0xFF1A237E).copy(alpha = 0.5f),
                radius = size.width * 0.8f,
                center = Offset(size.width / 2, size.height * 1.2f)
            )
        }

        Column(
            modifier = Modifier.padding(32.dp),
            horizontalAlignment = Alignment.CenterHorizontally
        ) {
            Text(
                text = "ЗЕМЛЯ ПАЛА",
                color = Color.White, fontSize = 36.sp, fontWeight = FontWeight.Black, letterSpacing = 4.sp
            )
            Spacer(Modifier.height(16.dp))
            Text(
                text = "Вы — последний командир ковчега «Оверлорд». Ваш корабль разбился на орбите неизвестной планеты. Системы жизнеобеспечения на грани отказа. Температура за бортом — абсолютный ноль.",
                color = Color.LightGray, fontSize = 16.sp, textAlign = TextAlign.Center, lineHeight = 24.sp
            )
            Spacer(Modifier.height(16.dp))
            Text(
                text = "Ваша задача — построить колонию, найти ресурсы и выжить. Но помните: вы не одни в этой пустоте.",
                color = Color(0xFF00E5FF).copy(alpha = alpha), fontSize = 16.sp, textAlign = TextAlign.Center, fontWeight = FontWeight.Bold
            )
            Spacer(Modifier.height(48.dp))
            Button(
                onClick = onStartGame,
                modifier = Modifier.fillMaxWidth().height(60.dp),
                colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF00E5FF))
            ) {
                Text("НАЧАТЬ ВЫЖИВАНИЕ", color = Color.Black, fontSize = 18.sp, fontWeight = FontWeight.Bold)
            }
        }
    }
}
