package com.stellar.exile.ui.screen

import android.content.Context
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.stellar.exile.ui.viewmodel.GameViewModel

@Composable
fun MainMenuScreen(
    context: Context, 
    viewModel: GameViewModel, 
    onStartGame: () -> Unit
) {
    Box(modifier = Modifier.fillMaxSize().background(Color(0xFF05070A)), contentAlignment = Alignment.Center) {
        Column(horizontalAlignment = Alignment.CenterHorizontally) {
            Text("STELLAR", color = Color.White, fontSize = 48.sp, fontWeight = FontWeight.Black, letterSpacing = 8.sp)
            Text("EXILE", color = Color(0xFF00E5FF), fontSize = 48.sp, fontWeight = FontWeight.Black, letterSpacing = 12.sp)
            Spacer(Modifier.height(64.dp))
            Button(onClick = onStartGame, modifier = Modifier.fillMaxWidth().padding(32.dp).height(60.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF00E5FF))) {
                Text("НАЧАТЬ ВЫЖИВАНИЕ", color = Color.Black, fontSize = 18.sp, fontWeight = FontWeight.Bold)
            }
        }
    }
}
