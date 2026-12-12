package com.stellar.exile.ui.screen

import androidx.compose.animation.core.animateFloatAsState // <--- ДОБАВЛЕН ИМПОРТ
import androidx.compose.animation.core.tween               // <--- ДОБАВЛЕН ИМПОРТ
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
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.ui.viewmodel.GameViewModel

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState, onRestart: () -> Unit) {
    var selectedTab by remember { mutableIntStateOf(0) }

    Column(modifier = Modifier.fillMaxSize().background(Color(0xFF0F111A))) {
        // HUD
        Surface(color = Color(0xFF1A1D29), shadowElevation = 8.dp) {
            Row(modifier = Modifier.fillMaxWidth().padding(8.dp), horizontalArrangement = Arrangement.SpaceBetween) {
                Text("БР: ${state.battleRating}", color = Color.Magenta, fontSize = 14.sp)
                Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 12.sp)
                Text("⚙ ${state.resources.scrap.toInt()}", color = Color.LightGray, fontSize = 12.sp)
            }
        }

        TabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent, contentColor = Color.Cyan) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БАЗА", fontSize = 12.sp) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("ИВЕНТЫ", fontSize = 12.sp) }
        }

        Column(modifier = Modifier.weight(1f).padding(16.dp)) {
            when (selectedTab) {
                0 -> {
                    Column(horizontalAlignment = Alignment.CenterHorizontally) {
                        Text("РЕАКТОР: УР. ${state.reactorLevel}", color = Color.Cyan, fontSize = 20.sp)
                        Button(onClick = { viewModel.onUpgradeReactorClicked() }, modifier = Modifier.fillMaxWidth().padding(4.dp)) { Text("УЛУЧШИТЬ РЕАКТОР") }
                        Text(state.currentEnemy.name, color = Color.Red, fontSize = 18.sp)
                        Button(onClick = { viewModel.onAttackEnemyClicked() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("АТАКОВАТЬ") }
                    }
                }
                1 -> {
                    Column(horizontalAlignment = Alignment.CenterHorizontally) {
                        Text("СОБЫТИЯ", color = Color.Yellow, fontSize = 18.sp)
                        Button(onClick = { viewModel.onBearAttack() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("ОХОТА") }
                    }
                }
            }
        }

        Surface(color = Color(0xFF1A1D29), modifier = Modifier.fillMaxWidth()) {
            Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 12.sp, modifier = Modifier.padding(12.dp))
        }
    }
}
