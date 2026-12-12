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
                Text("БР: ${state.battleRating}", color = Color.Magenta, fontSize = 12.sp)
                Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 10.sp)
                Text("⚙ ${state.resources.scrap.toInt()}", color = Color.LightGray, fontSize = 10.sp)
            }
        }

        ScrollableTabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent, contentColor = Color.Cyan, edgePadding = 0.dp) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БАЗА", fontSize = 9.sp) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("БИО", fontSize = 9.sp) }
            Tab(selected = selectedTab == 2, onClick = { selectedTab = 2 }) { Text("ПРОМЗОНА", fontSize = 9.sp) }
        }

        Column(modifier = Modifier.weight(1f).padding(8.dp).verticalScroll(rememberScrollState())) {
            when (selectedTab) {
                0 -> { // БАЗА
                    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                        Text("РЕАКТОР: УР. ${state.reactorLevel}", color = Color.Cyan, fontSize = 18.sp)
                        Button(onClick = { viewModel.onAttackEnemyClicked() }, modifier = Modifier.fillMaxWidth().padding(8.dp)) { Text("АТАКОВАТЬ") }
                    }
                }
                1 -> { // БИОЛАБОРАТОРИЯ
                    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                        Text("БИОЛАБОРАТОРИЯ", color = Color.Green, fontSize = 18.sp, fontWeight = FontWeight.Bold)
                        Spacer(Modifier.height(16.dp))
                        
                        GameConfig.BIO_UPGRADES.forEachIndexed { index, name ->
                            Card(modifier = Modifier.fillMaxWidth().padding(4.dp), colors = CardDefaults.cardColors(containerColor = if (state.bioUpgrades[index]) Color(0xFF1A3366) else Color(0xFF1A1D29))) {
                                Row(modifier = Modifier.padding(12.dp).fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween, verticalAlignment = Alignment.CenterVertically) {
                                    Text(name, color = if (state.bioUpgrades[index]) Color.Cyan else Color.White, fontSize = 12.sp)
                                    if (!state.bioUpgrades[index]) {
                                        Button(onClick = { viewModel.onUpgradeBioClicked(index) }, enabled = state.resources.gold >= GameConfig.BIO_UPGRADE_COST) {
                                            Text("${GameConfig.BIO_UPGRADE_COST}🪙", fontSize = 10.sp)
                                        }
                                    } else {
                                        Text("АКТИВНО", color = Color.Green, fontSize = 10.sp)
                                    }
                                }
                            }
                        }
                    }
                }
                2 -> { // ПРОМЗОНА
                    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxWidth()) {
                        Text("ПРОМЗОНА", color = Color.Yellow, fontSize = 18.sp, fontWeight = FontWeight.Bold)
                        Spacer(Modifier.height(16.dp))
                        
                        GameConfig.INDUSTRIAL_ZONES.forEachIndexed { index, name ->
                            Card(modifier = Modifier.fillMaxWidth().padding(4.dp), colors = CardDefaults.cardColors(containerColor = if (state.capturedZones[index]) Color(0xFF1A3366) else Color(0xFF1A1D29))) {
                                Row(modifier = Modifier.padding(12.dp).fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween, verticalAlignment = Alignment.CenterVertically) {
                                    Text(name, color = if (state.capturedZones[index]) Color.Cyan else Color.White, fontSize = 14.sp)
                                    if (!state.capturedZones[index]) {
                                        Button(onClick = { viewModel.onCaptureZoneClicked(index) }, enabled = state.resources.gold >= GameConfig.ZONE_CAPTURE_COST) {
                                            Text("ЗАХВАТИТЬ (${GameConfig.ZONE_CAPTURE_COST})", fontSize = 10.sp)
                                        }
                                    } else {
                                        Text("+ДОХОД", color = Color.Green, fontSize = 10.sp)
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
