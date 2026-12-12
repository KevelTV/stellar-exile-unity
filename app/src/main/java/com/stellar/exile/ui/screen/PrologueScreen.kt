package com.stellar.exile.ui.screen

import androidx.compose.animation.AnimatedVisibility
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.geometry.Size
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.ui.components.IsoCityCanvas
import com.stellar.exile.ui.viewmodel.GameViewModel
import kotlinx.coroutines.delay

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState, onRestart: () -> Unit) {
    var selectedTab by remember { mutableIntStateOf(0) }
    val bgColor = if (state.isGameOver) Color(0xFF2B0000) else Color(0xFF0F111A)
    val context = LocalContext.current

    // (Здесь должны быть Диалоги Кризиса, Финала и Game Over, но для сборки мы их опускаем, 
    // если они у тебя были — они не мешают, главное чтобы скобки сходились)

    Column(modifier = Modifier.fillMaxSize().background(bgColor)) {
        // HUD
        Surface(color = Color(0xFF1A1D29), shadowElevation = 8.dp) {
            Row(modifier = Modifier.fillMaxWidth().padding(8.dp), horizontalArrangement = Arrangement.SpaceBetween) {
                Text("⚙ ${state.resources.scrap.toInt()}", color = Color.LightGray, fontSize = 11.sp)
                Text("💨 ${state.resources.oxygen.toInt()}", color = Color.Cyan, fontSize = 11.sp)
                Text("☣ ${state.resources.infection.toInt()}", color = Color.Magenta, fontSize = 11.sp)
                Text("💎 ${state.resources.artifacts}", color = Color(0xFFFFD54F), fontSize = 11.sp)
                Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 11.sp)
                Text("⭐ ${state.resources.prestige}", color = Color.White, fontSize = 11.sp)
            }
        }

        // ЭНЕРГИЯ
        Column(modifier = Modifier.padding(16.dp), horizontalAlignment = Alignment.CenterHorizontally) {
            Text("ЭНЕРГИЯ: ${state.energy.toInt()}", color = if (state.energy < 20) Color.Red else Color.Cyan, fontSize = 20.sp, fontWeight = FontWeight.Bold)
            LinearProgressIndicator(progress = { state.energy / GameConfig.MAX_ENERGY }, modifier = Modifier.fillMaxWidth().height(8.dp), color = if (state.energy < 20) Color.Red else Color.Cyan, trackColor = Color.Black)
        }

        // ВКЛАДКИ
        ScrollableTabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent, contentColor = Color.Cyan, edgePadding = 0.dp) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БАЗА", fontSize = 10.sp) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("АРМИЯ", fontSize = 10.sp) }
            Tab(selected = selectedTab == 2, onClick = { selectedTab = 2 }) { Text("ПОХОД", fontSize = 10.sp) }
            Tab(selected = selectedTab == 3, onClick = { selectedTab = 3 }) { Text("PvP", fontSize = 10.sp) }
            Tab(selected = selectedTab == 4, onClick = { selectedTab = 4 }) { Text("АЛЬЯНС", fontSize = 10.sp) }
            Tab(selected = selectedTab == 5, onClick = { selectedTab = 5 }) { Text("НАУКА", fontSize = 10.sp) }
            Tab(selected = selectedTab == 6, onClick = { selectedTab = 6 }) { Text("РЫНОК", fontSize = 10.sp) }
            Tab(selected = selectedTab == 7, onClick = { selectedTab = 7 }) { Text("КРАФТ", fontSize = 10.sp) }
            Tab(selected = selectedTab == 8, onClick = { selectedTab = 8 }) { Text("МЕТА", fontSize = 10.sp) }
            Tab(selected = selectedTab == 9, onClick = { selectedTab = 9 }) { Text("ЗДАНИЯ", fontSize = 10.sp) }
        }

        Column(modifier = Modifier.weight(1f).padding(16.dp).verticalScroll(rememberScrollState()), horizontalAlignment = Alignment.CenterHorizontally) {
            when (selectedTab) {
                0 -> {
                    Text("МОДУЛИ: ${state.modulesBuilt}", color = Color.White, fontSize = 18.sp, fontWeight = FontWeight.Bold)
                    Spacer(Modifier.height(16.dp))
                    
                    // ИСПОЛЬЗУЕМ НОВЫЙ 3D-ГОРОД
                    Box(contentAlignment = Alignment.Center) {
                        IsoCityCanvas(modules = state.modulesBuilt, onClick = { viewModel.onCityClicked(context) })
                        AnimatedVisibility(visible = state.clickFloatingText != null) {
                            Text(state.clickFloatingText ?: "", color = Color.Green, fontSize = 20.sp, fontWeight = FontWeight.Bold, modifier = Modifier.offset(y = (-40).dp))
                        }
                    }
                    
                    Spacer(Modifier.height(16.dp))
                    GameButton("ЗАПУСТИТЬ РЕАКТОР", Color(0xFFE53935), enabled = state.resources.fuel > 0) { viewModel.onAddFuelClicked(context) }
                    Spacer(Modifier.height(12.dp))
                    GameButton("ПОСТРОИТЬ КУПОЛ", Color(0xFF1E88E5), enabled = state.resources.scrap >= GameConfig.BUILD_COST) { viewModel.onBuildModuleClicked(context) }
                }
                1 -> {
                    Text("АРМИЯ", color = Color.White, fontSize = 18.sp)
                    Text("Солдаты: ${state.armyCount} | Турели: ${state.turretCount}", color = Color.LightGray)
                    Spacer(Modifier.height(16.dp))
                    GameButton("ОБУЧИТЬ (${GameConfig.ARMY_COST.toInt()})", Color(0xFF43A047), enabled = state.resources.scrap >= GameConfig.ARMY_COST) { viewModel.onBuildArmyClicked() }
                }
                2 -> {
                    GameButton("ЭКСПЕДИЦИЯ", Color(0xFF43A047), enabled = !state.isExpeditionActive && state.resources.oxygen >= 10f) { viewModel.onStartExpeditionClicked() }
                }
                3 -> {
                    Text("РЕЙТИНГ PvP: ${state.pvpRating}", color = Color.White, fontSize = 18.sp)
                    GameButton("АТАКОВАТЬ", Color(0xFFD32F2F), enabled = state.resources.scrap >= GameConfig.RAID_COST) { viewModel.onRaidClicked() }
                }
                4 -> {
                    if (!state.isInAlliance) GameButton("ВСТУПИТЬ В АЛЬЯНС", Color(0xFF1976D2), enabled = true) { viewModel.onJoinAllianceClicked() }
                    else {
                        Text("БОСС: HP ${state.bossHp}", color = Color.Red)
                        GameButton("АТАКА БОССА", Color(0xFFE65100), enabled = state.resources.scrap >= GameConfig.BOSS_ATTACK_COST) { viewModel.onAttackBossClicked() }
                    }
                }
                5 -> GameButton("УЛУЧШИТЬ ДОБЫЧУ", Color(0xFF00BCD4), enabled = state.resources.scrap >= 100) { viewModel.onResearchClicked(1) }
                6 -> {
                    Text("РЫНОК", color = Color.White, fontSize = 18.sp)
                    GameButton("ПРОДАТЬ ЛОМ", Color(0xFFFFB300), enabled = state.resources.scrap >= GameConfig.MARKET_TRADE_COST) { viewModel.onTradeMarketClicked() }
                }
                7 -> {
                    Text("КРАФТ", color = Color.White, fontSize = 18.sp)
                    GameButton("СОЗДАТЬ ЭКИПИРОВКУ", Color(0xFF8E24AA), enabled = state.resources.scrap >= GameConfig.GEAR_CRAFT_COST) { viewModel.onCraftGearClicked() }
                }
                8 -> {
                    Text("ПРЕСТИЖ", color = Color.White, fontSize = 18.sp)
                    GameButton("СБРОСИТЬ ИГРУ (10 модулей)", Color(0xFFFFD54F), enabled = state.modulesBuilt >= 10) { viewModel.onPrestigeClicked() }
                }
                9 -> {
                    Text("ШТАБ: УР. ${state.hqLevel}", color = Color.White, fontSize = 18.sp)
                    GameButton("УЛУЧШИТЬ ШТАБ", Color(0xFF1976D2), enabled = state.resources.scrap >= GameConfig.HQ_UPGRADE_COST) { viewModel.onUpgradeHQClicked() }
                }
            }
        }

        Surface(color = Color(0xFF1A1D29), modifier = Modifier.fillMaxWidth()) {
            Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 12.sp, modifier = Modifier.padding(12.dp), textAlign = TextAlign.Center)
        }
    }

    LaunchedEffect(state.clickFloatingText) {
        if (state.clickFloatingText != null) {
            delay(800)
            viewModel.clearFloatingText()
        }
    }
}

@Composable
fun GameButton(text: String, color: Color, enabled: Boolean, onClick: () -> Unit) {
    Button(onClick = onClick, enabled = enabled, modifier = Modifier.fillMaxWidth().height(48.dp), shape = RoundedCornerShape(8.dp), colors = ButtonDefaults.buttonColors(containerColor = color, disabledContainerColor = Color.DarkGray)) {
        Text(text, fontSize = 12.sp, fontWeight = FontWeight.Bold, color = Color.White)
    }
}
