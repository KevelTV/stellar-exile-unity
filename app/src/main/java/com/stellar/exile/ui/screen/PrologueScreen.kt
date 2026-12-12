package com.stellar.exile.ui.screen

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
        Surface(color = Color(0xFF1A1D29), shadowElevation = 8.dp) {
            Row(modifier = Modifier.fillMaxWidth().padding(8.dp), horizontalArrangement = Arrangement.SpaceBetween) {
                Text("БР: ${state.battleRating}", color = Color.Magenta, fontSize = 12.sp)
                Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 10.sp)
                Text("💎 ${state.resources.crystals}", color = Color.Cyan, fontSize = 10.sp)
            }
        }

        if (state.activeEvent != GameConfig.EVENT_NONE) {
            Surface(color = Color(0xFFD32F2F), modifier = Modifier.fillMaxWidth()) {
                Column(modifier = Modifier.padding(8.dp), horizontalAlignment = Alignment.CenterHorizontally) {
                    Text(GameConfig.getEventName(state.activeEvent), color = Color.White, fontWeight = FontWeight.Bold)
                    Text("Время: ${state.eventTimer}с | Очки: ${state.eventScore}", color = Color.White, fontSize = 10.sp)
                }
            }
        }

        TabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent, contentColor = Color.Cyan) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БАЗА", fontSize = 12.sp) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("ИВЕНТ", fontSize = 12.sp) }
        }

        Column(modifier = Modifier.weight(1f).padding(16.dp)) {
            when (selectedTab) {
                0 -> Text("МОДУЛИ: ${state.reactorLevel}", color = Color.White)
                1 -> {
                    Column(horizontalAlignment = Alignment.CenterHorizontally) {
                        Text("АКТИВНЫЙ ИВЕНТ", color = Color.Yellow, fontSize = 20.sp)
                        Spacer(Modifier.height(16.dp))
                        
                        when (state.activeEvent) {
                            GameConfig.EVENT_BEAR_HUNT -> {
                                LinearProgressIndicator(progress = { state.bossHp.toFloat() / 10000f }, modifier = Modifier.fillMaxWidth().height(20.dp), color = Color.Red)
                                Button(onClick = { viewModel.onBearAttack() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("В АТАКУ (с союзниками)") }
                            }
                            GameConfig.EVENT_LUCKY_WHEEL -> {
                                Button(onClick = { viewModel.onWheelSpin(state.heroes.firstOrNull()?.id ?: 0) }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("КРУТИТЬ (50 Кристаллов)") }
                            }
                            GameConfig.EVENT_ASTEROID_DEFENSE -> {
                                Text("Волна: ${state.waveCount}", color = Color.White)
                                Button(onClick = { viewModel.onAsteroidDefend() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("ЗАЩИЩАТЬ") }
                            }
                            GameConfig.EVENT_SVS_SIMULATION -> {
                                Button(onClick = { viewModel.onSvSAttack() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("ФАРМИТЬ ОЧКИ") }
                            }
                            GameConfig.EVENT_METEOR_STORM -> {
                                Button(onClick = { viewModel.onMeteorAction() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("СОБРАТЬ ЛУТ (с риском)") }
                            }
                            GameConfig.EVENT_GOLD_RUSH -> {
                                Button(onClick = { viewModel.onGoldRushAction() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("ФАРМИТЬ ЗОЛОТО") }
                            }
                            GameConfig.EVENT_SWARM -> {
                                Text("Волна: ${state.waveCount}", color = Color.White)
                                Button(onClick = { viewModel.onSwarmAction() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("ОТБИТЬ ВОЛНУ") }
                            }
                            GameConfig.EVENT_ALLIANCE_DONATE -> {
                                Button(onClick = { viewModel.onDonate() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("ПОЖЕРТВОВАТЬ (50 Лома)") }
                            }
                            else -> Text("Нет ивента", color = Color.Gray)
                        }
                    }
                }
            }
        }

        Surface(color = Color(0xFF1A1D29), modifier = Modifier.fillMaxWidth()) {
            Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 12.sp, modifier = Modifier.padding(12.dp))
        }
    }
}
