package com.stellar.exile.ui.screen

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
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
                Text("БР: ${state.battleRating}", color = Color.Magenta, fontSize = 16.sp)
                Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 12.sp)
                Text("💎 ${state.resources.crystals}", color = Color.Cyan, fontSize = 12.sp)
            }
        }

        TabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent, contentColor = Color.Cyan) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БОЙ", fontSize = 12.sp) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("АРМИЯ", fontSize = 12.sp) }
            Tab(selected = selectedTab == 2, onClick = { selectedTab = 2 }) { Text("ГЕРОИ", fontSize = 12.sp) }
        }

        Column(modifier = Modifier.weight(1f).padding(16.dp)) {
            when (selectedTab) {
                0 -> {
                    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                        Text(state.currentEnemy.name, color = Color.Red, fontSize = 18.sp)
                        Text("Враг: ${state.currentEnemy.type}", color = Color.Yellow, fontSize = 12.sp)
                        LinearProgressIndicator(progress = { state.currentEnemy.hp.toFloat() / (500f + state.battleRating * 50) }, modifier = Modifier.fillMaxWidth().height(20.dp), color = Color.Red)
                        
                        Text("Совет: ${when(state.currentEnemy.type) {
                            GameConfig.TROOP_EXO -> "Используйте Дронов!"
                            GameConfig.TROOP_STRIKER -> "Используйте Экзо-скелетов!"
                            else -> "Используйте Штурмовиков!"
                        }}", color = Color.Green, fontSize = 12.sp)
                        
                        Spacer(Modifier.height(16.dp))
                        Button(onClick = { viewModel.onAttackEnemyClicked() }, modifier = Modifier.fillMaxWidth()) {
                            Text("АТАКОВАТЬ")
                        }
                    }
                }
                1 -> {
                    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                        Text("Экзо-скелеты: ${state.army.exoskeletons}", color = Color.White)
                        Text("Штурмовики: ${state.army.strikers}", color = Color.White)
                        Text("Дроны-снайперы: ${state.army.drones}", color = Color.White)
                        Spacer(Modifier.height(16.dp))
                        Button(onClick = { viewModel.onRecruitTroopsClicked(1) }, modifier = Modifier.fillMaxWidth().padding(4.dp)) { Text("НАНЯТЬ ЭКЗО-СКЕЛЕТОВ (50 Золота)") }
                        Button(onClick = { viewModel.onRecruitTroopsClicked(2) }, modifier = Modifier.fillMaxWidth().padding(4.dp)) { Text("НАНЯТЬ ШТУРМОВИКОВ (50 Золота)") }
                        Button(onClick = { viewModel.onRecruitTroopsClicked(3) }, modifier = Modifier.fillMaxWidth().padding(4.dp)) { Text("НАНЯТЬ ДРОНОВ (50 Золота)") }
                    }
                }
                2 -> {
                    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                        Button(onClick = { viewModel.onSummonHeroClicked() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) {
                            Text("ПРИЗВАТЬ ГЕРОЯ (100 Кристаллов)")
                        }
                        LazyColumn(modifier = Modifier.fillMaxSize()) {
                            items(state.heroes) { hero ->
                                Card(modifier = Modifier.fillMaxWidth().padding(4.dp), colors = CardDefaults.cardColors(containerColor = if (hero.id == state.activeHeroId) Color(0xFF1A3366) else Color(0xFF1A1D29))) {
                                    Row(modifier = Modifier.padding(8.dp).fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween, verticalAlignment = Alignment.CenterVertically) {
                                        Column {
                                            Text("${hero.name} (Поколение ${hero.generation})", color = Color.White, fontWeight = FontWeight.Bold)
                                            Text("Навык: ${hero.skill}", color = Color.Cyan, fontSize = 10.sp)
                                        }
                                        Button(onClick = { viewModel.onSetActiveHeroClicked(hero.id) }, enabled = hero.id != state.activeHeroId) {
                                            Text("В ОТРЯД", fontSize = 10.sp)
                                        }
                                    }
                                }
                            }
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
