package com.stellar.exile.ui.screen

import android.content.Context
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
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.window.Dialog

@Composable
fun MainMenuScreen(context: Context, viewModel: com.stellar.exile.ui.viewmodel.GameViewModel, onStartGame: () -> Unit) {
    var showSettings by remember { mutableStateOf(false) }
    val state by viewModel.gameState.collectAsState()

    if (showSettings) {
        Dialog(onDismissRequest = { showSettings = false }) {
            Surface(shape = MaterialTheme.shapes.medium, color = Color(0xFF1A1D29)) {
                Column(modifier = Modifier.padding(24.dp)) {
                    Text("НАСТРОЙКИ", color = Color.White, fontSize = 20.sp, fontWeight = FontWeight.Bold)
                    Spacer(Modifier.height(16.dp))
                    Row(verticalAlignment = Alignment.CenterVertically, modifier = Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween) {
                        Text("Звук", color = Color.White)
                        Switch(checked = state.soundEnabled, onCheckedChange = { viewModel.toggleSound() })
                    }
                    Row(verticalAlignment = Alignment.CenterVertically, modifier = Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween) {
                        Text("Вибрация", color = Color.White)
                        Switch(checked = state.vibrationEnabled, onCheckedChange = { viewModel.toggleVibration() })
                    }
                    Spacer(Modifier.height(16.dp))
                    Button(onClick = { showSettings = false }, modifier = Modifier.fillMaxWidth()) {
                        Text("ЗАКРЫТЬ")
                    }
                }
            }
        }
    }

    val infiniteTransition = rememberInfiniteTransition(label = "stars")
    val starOffset by infiniteTransition.animateFloat(
        initialValue = 0f, targetValue = 1000f,
        animationSpec = infiniteRepeatable(tween(10000, easing = LinearEasing), RepeatMode.Restart), label = "offset"
    )

    Box(modifier = Modifier.fillMaxSize().background(Color(0xFF05070A))) {
        Canvas(modifier = Modifier.fillMaxSize()) {
            for (i in 0..100) {
                val x = (i * 130f) % size.width
                val y = (i * 70f + starOffset) % size.height
                drawCircle(Color.White, radius = if (i % 3 == 0) 2f else 1f, center = Offset(x, y))
            }
        }

        Column(modifier = Modifier.fillMaxSize().padding(32.dp), horizontalAlignment = Alignment.CenterHorizontally, verticalArrangement = Arrangement.Center) {
            Text("STELLAR", color = Color.White, fontSize = 48.sp, fontWeight = FontWeight.Black, letterSpacing = 8.sp)
            Text("EXILE", color = Color(0xFF00E5FF), fontSize = 48.sp, fontWeight = FontWeight.Black, letterSpacing = 12.sp)
            Spacer(Modifier.height(16.dp))
            Text("LAST ORBIT", color = Color.Gray, fontSize = 16.sp, letterSpacing = 4.sp)
            Spacer(Modifier.height(64.dp))
            Button(onClick = onStartGame, modifier = Modifier.fillMaxWidth().height(60.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF00E5FF))) {
                Text("НАЧАТЬ ВЫЖИВАНИЕ", color = Color.Black, fontSize = 18.sp, fontWeight = FontWeight.Bold)
            }
            Spacer(Modifier.height(16.dp))
            OutlinedButton(onClick = { showSettings = true }, modifier = Modifier.fillMaxWidth().height(60.dp), border = androidx.compose.foundation.BorderStroke(2.dp, Color(0xFF00E5FF))) {
                Text("НАСТРОЙКИ", color = Color(0xFF00E5FF), fontSize = 18.sp)
            }
        }
    }
}
