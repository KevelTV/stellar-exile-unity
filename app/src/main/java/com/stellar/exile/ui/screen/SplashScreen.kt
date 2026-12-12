package com.stellar.exile.ui.screen

import androidx.compose.animation.core.*
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import kotlinx.coroutines.delay

@Composable
fun SplashScreen(onFinished: () -> Unit) {
    var visible by remember { mutableStateOf(true) }
    
    LaunchedEffect(Unit) {
        delay(2000) // Ждем 2 секунды
        onFinished()
    }

    Box(modifier = Modifier.fillMaxSize().background(Color(0xFF0F111A)), contentAlignment = Alignment.Center) {
        Column(horizontalAlignment = Alignment.CenterHorizontally) {
            Text("ИНИЦИАЛИЗАЦИЯ...", color = Color.Gray, fontSize = 14.sp, letterSpacing = 2.sp)
            Spacer(Modifier.height(24.dp))
            CircularProgressIndicator(color = Color(0xFF00E5FF), strokeWidth = 2.dp)
            Spacer(Modifier.height(24.dp))
            Text("Проверка систем жизнеобеспечения", color = Color.White, fontSize = 12.sp)
        }
    }
}
