package com.stellar.exile.ui.screen

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.ui.viewmodel.GameViewModel

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState, onRestart: () -> Unit) {
    var selectedTab by remember { mutableIntStateOf(0) }

    Column(modifier = Modifier.fillMaxSize().background(Color(0xFF0F111A))) {
        // HUD
        Surface(color = Color(0xFF1A1D29), shadowElevation = 8.dp) {
            Row(modifier = Modifier.fillMaxWidth().padding(8.dp), horizontalArrangement = Arrangement.SpaceBetween) {
                Text("БР: ${state.battleRating}", color = Color.Magenta, fontSize = 12.sp)
                Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 10.sp)
                Text("⚙ ${state.resources.scrap.toInt()}", color = Color.LightGray, fontSize = 10.sp)
            }
        }

        ScrollableTabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent, contentColor = Color.Cyan, edgePadding = 0.dp) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БАЗА", fontSize = 10.sp) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("ГЕРОИ", fontSize = 10.sp) }
        }

        Column(modifier = Modifier.weight(1f).padding(8.dp).verticalScroll(rememberScrollState())) {
            when (selectedTab) {
                0 -> {
                    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                        Text("РЕАКТОР: УР. ${state.reactorLevel}", color = Color.Cyan, fontSize = 18.sp)
                        Button(onClick = { viewModel.onUpgradeReactorClicked() }, modifier = Modifier.fillMaxWidth().padding(4.dp)) { Text("УЛУЧШИТЬ РЕАКТОР") }
                        Text(state.currentEnemy.name, color = Color.Red, fontSize = 16.sp)
                        Button(onClick = { viewModel.onAttackEnemyClicked() }, modifier = Modifier.fillMaxWidth().padding(4.dp)) { Text("АТАКОВАТЬ") }
                    }
                }
                1 -> {
                    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                        Text("ГЕРОИ", color = Color.White, fontSize = 18.sp)
                        state.heroes.forEach { hero ->
                            Card(modifier = Modifier.fillMaxWidth().padding(4.dp), colors = CardDefaults.cardColors(containerColor = Color(0xFF1A1D29))) {
                                Column(modifier = Modifier.padding(8.dp)) {
                                    Text("${hero.name} (Ур. ${hero.level})", color = Color.White)
                                    Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                                        Button(onClick = { viewModel.onResetHeroClicked(hero.id) }, enabled = hero.level > 1) {
                                            Text("СБРОС", fontSize = 10.sp)
                                        }
                                        Button(onClick = { viewModel.onAssignToTrainingSlotClicked(hero.id) }, enabled = !hero.isInTrainingSlot) {
                                            Text("В СЛОТ", fontSize = 10.sp)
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
            Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 10.sp, modifier = Modifier.padding(8.dp))
        }
    }
}
