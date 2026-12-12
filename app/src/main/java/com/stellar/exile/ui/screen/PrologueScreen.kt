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
import androidx.compose.ui.platform.LocalContext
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
                Text("БР: ${state.battleRating}", color = Color.Magenta, fontSize = 16.sp, fontWeight = FontWeight.Bold)
                Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 12.sp)
                Text("🏳️ ${GameConfig.FACTIONS[state.currentFaction]}", color = Color.Cyan, fontSize = 10.sp)
            }
        }

        ScrollableTabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent, contentColor = Color.Cyan, edgePadding = 0.dp) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БОСС", fontSize = 10.sp) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("ФРАКЦИИ", fontSize = 10.sp) }
        }

        Column(modifier = Modifier.weight(1f).padding(16.dp).verticalScroll(rememberScrollState()), horizontalAlignment = Alignment.CenterHorizontally) {
            when (selectedTab) {
                0 -> {
                    // Мировое событие
                    if (state.worldEventActive) {
                        Text("МИРОВОЕ СОБЫТИЕ: ${state.worldEventName}", color = Color.Red, fontSize = 18.sp, fontWeight = FontWeight.Bold)
                        LinearProgressIndicator(progress = { state.worldEventHp.toFloat() / state.worldEventMaxHp }, modifier = Modifier.fillMaxWidth().height(20.dp), color = Color.Red)
                        Button(onClick = { viewModel.onAttackWorldEventClicked() }, modifier = Modifier.fillMaxWidth().padding(8.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFFD32F2F))) {
                            Text("АТАКОВАТЬ СОБЫТИЕ")
                        }
                    }
                    
                    Text(state.currentBoss.name, color = Color.Red, fontSize = 18.sp)
                    LinearProgressIndicator(progress = { state.currentBoss.hp.toFloat() / state.currentBoss.maxHp }, modifier = Modifier.fillMaxWidth().height(20.dp), color = Color.Red)
                    Button(onClick = { viewModel.onAttackBossClicked() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) {
                        Text("АТАКОВАТЬ БОССА")
                    }
                }
                1 -> {
                    Text("ВЫБОР ФРАКЦИИ", color = Color.White, fontSize = 18.sp, fontWeight = FontWeight.Bold)
                    Text("Репутация: ${state.resources.factionRep}", color = Color.Green)
                    Spacer(Modifier.height(16.dp))
                    GameConfig.FACTIONS.forEachIndexed { index, faction ->
                        Button(onClick = { viewModel.onSwitchFactionClicked(index) }, modifier = Modifier.fillMaxWidth().padding(4.dp), colors = ButtonDefaults.buttonColors(containerColor = if (state.currentFaction == index) Color(0xFF43A047) else Color.DarkGray)) {
                            Text(faction)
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
