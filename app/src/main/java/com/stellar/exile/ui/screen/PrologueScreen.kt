package com.stellar.exile.ui.screen

import androidx.compose.animation.core.*
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.alpha
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.ui.viewmodel.GameViewModel

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState) {
    val infiniteTransition = rememberInfiniteTransition(label = "pulse")
    val buttonAlpha by infiniteTransition.animateFloat(
        initialValue = 0.6f, targetValue = 1f,
        animationSpec = infiniteRepeatable(animation = tween(800, easing = LinearEasing), repeatMode = RepeatMode.Reverse), label = "alpha"
    )

    val animatedEnergy by animateFloatAsState(
        targetValue = state.energy, animationSpec = tween(durationMillis = 1000), label = "energy"
    )

    val bgColor = if (state.isGameOver) Color(0xFF3B0000) else Color(0xFF0F111A)

    Column(
        modifier = Modifier.fillMaxSize().background(bgColor).padding(16.dp),
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.Center
    ) {
        Text("Stellar Exile: Last Orbit", color = Color.White, fontSize = 26.sp, fontWeight = FontWeight.Bold)
        Spacer(Modifier.height(8.dp))
        Text(
            text = if (state.isGameOver) "СИСТЕМА УНИЧТОЖЕНА" else "День 0. Запустите реактор.",
            color = if (state.isGameOver) Color.Red else Color.Gray, fontSize = 14.sp, fontWeight = if (state.isGameOver) FontWeight.Bold else FontWeight.Normal
        )
        Spacer(Modifier.height(32.dp))

        Text("ЭНЕРГИЯ: ${state.energy.toInt()} / ${GameConfig.MAX_ENERGY.toInt()}", color = Color.Cyan)
        LinearProgressIndicator(
            progress = { animatedEnergy / GameConfig.MAX_ENERGY },
            modifier = Modifier.fillMaxWidth().height(16.dp),
            color = if (state.energy < 20) Color.Red else Color.Cyan, trackColor = Color.DarkGray
        )
        
        Spacer(Modifier.height(16.dp))
        
        Row(horizontalArrangement = Arrangement.SpaceBetween, modifier = Modifier.fillMaxWidth()) {
            Text("ТОПЛИВО: ${state.resources.fuel.toInt()}", color = Color.Yellow)
            Text("ЛОМ: ${state.resources.scrap.toInt()}", color = Color(0xFFB0BEC5))
            Text("КИСЛОРОД: ${state.resources.oxygen.toInt()}%", color = Color(0xFF81D4FA))
        }

        Spacer(Modifier.height(16.dp))
        Text("МОДУЛИ: ${state.modulesBuilt}", color = Color.White, fontSize = 18.sp)

        Spacer(Modifier.height(32.dp))

        val buttonModifier = if (state.resources.fuel <= 1 && state.resources.fuel > 0) {
            Modifier.fillMaxWidth().height(56.dp).alpha(buttonAlpha)
        } else {
            Modifier.fillMaxWidth().height(56.dp)
        }

        Button(
            onClick = { viewModel.onAddFuelClicked() },
            enabled = state.resources.fuel > 0 && !state.isGameOver,
            modifier = buttonModifier,
            colors = ButtonDefaults.buttonColors(containerColor = Color(0xFFE53935))
        ) { Text(if (state.isReactorOnline) "ПОДКИНУТЬ ТОПЛИВО" else "ЗАПУСТИТЬ РЕАКТОР", fontSize = 16.sp) }

        Spacer(Modifier.height(16.dp))

        Button(
            onClick = { viewModel.onBuildModuleClicked() },
            enabled = state.resources.scrap >= GameConfig.BUILD_COST && !state.isGameOver,
            modifier = Modifier.fillMaxWidth().height(56.dp),
            colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF1E88E5))
        ) { Text("ПОСТРОИТЬ КУПОЛ (${GameConfig.BUILD_COST.toInt()} лома)", fontSize = 16.sp) }
    }
}
