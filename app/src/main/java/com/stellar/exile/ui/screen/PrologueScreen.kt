package com.stellar.exile.ui.screen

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
import com.stellar.exile.ui.components.CityView
import com.stellar.exile.ui.components.FloatingDamageText
import com.stellar.exile.ui.components.SpaceBackground
import com.stellar.exile.ui.viewmodel.GameViewModel

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState, onRestart: () -> Unit) {
    var selectedTab by remember { mutableIntStateOf(0) }
    var damageTrigger by remember { mutableIntStateOf(0) }
    var lastDamage by remember { mutableIntStateOf(0) }
    
    // Отслеживаем изменение HP врага для триггера анимации урона
    var prevHp by remember { mutableStateOf(state.currentEnemy.hp) }
    LaunchedEffect(state.currentEnemy.hp) {
        if (state.currentEnemy.hp < prevHp) {
            lastDamage = prevHp - state.currentEnemy.hp
            damageTrigger++
        }
        prevHp = state.currentEnemy.hp
    }

    SpaceBackground {
        Column(modifier = Modifier.fillMaxSize()) {
            // HUD
            Surface(color = Color(0xFF1A1D29).copy(alpha = 0.8f), shadowElevation = 8.dp) {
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
                            Spacer(Modifier.height(8.dp))
                            
                            // Визуальный город
                            CityView(reactorLevel = state.reactorLevel)
                            
                            Spacer(Modifier.height(16.dp))
                            
                            // Враг и урон
                            Box(contentAlignment = Alignment.Center) {
                                Text(state.currentEnemy.name, color = Color.Red, fontSize = 16.sp)
                                FloatingDamageText(damage = lastDamage, trigger = damageTrigger)
                            }
                            
                            Button(onClick = { viewModel.onUpgradeReactorClicked() }, modifier = Modifier.fillMaxWidth().padding(4.dp)) {
                                Text("УЛУЧШИТЬ РЕАКТОР")
                            }
                            Button(onClick = { viewModel.onAttackEnemyClicked() }, modifier = Modifier.fillMaxWidth().padding(4.dp)) {
                                Text("АТАКОВАТЬ")
                            }
                        }
                    }
                    1 -> {
                        Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                            Text("ГЕРОИ", color = Color.White, fontSize = 18.sp)
                            state.heroes.forEach { hero ->
                                Card(modifier = Modifier.fillMaxWidth().padding(4.dp), colors = CardDefaults.cardColors(containerColor = Color(0xFF1A1D29))) {
                                    Column(modifier = Modifier.padding(8.dp)) {
                                        Text("${hero.name} (Ур. ${hero.level})", color = Color.White)
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Surface(color = Color(0xFF1A1D29).copy(alpha = 0.9f), modifier = Modifier.fillMaxWidth()) {
                Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 10.sp, modifier = Modifier.padding(8.dp))
            }
        }
    }
}
