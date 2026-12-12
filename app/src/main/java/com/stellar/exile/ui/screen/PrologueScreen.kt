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
import com.stellar.exile.ui.viewmodel.GameViewModel
import com.stellar.exile.ui.components.IsoCityCanvas
import kotlinx.coroutines.delay

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState, onRestart: () -> Unit) {
    var selectedTab by remember { mutableIntStateOf(0) }
    val bgColor = if (state.isGameOver) Color(0xFF2B0000) else Color(0xFF0F111A)
    val context = LocalContext.current

    ParallaxBackground {
        Column(modifier = Modifier.fillMaxSize()) {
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

        // ВКЛАДКИ (10 вкладок)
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
                0 -> { /* База (Модули и Клик) */ }
                1 -> { /* Армия */ }
                2 -> { /* Поход */ }
                3 -> { /* PvP (Щит, Рейд) */ }
                4 -> { /* Альянс (Подарки, Босс) */ }
                5 -> { /* Наука */ }
                6 -> { 
                    Text("РЫНОК", color = Color.White, fontSize = 18.sp)
                    GameButton("ПРОДАТЬ ЛОМ ЗА ЗОЛОТО", Color(0xFFFFB300), enabled = state.resources.scrap >= GameConfig.MARKET_TRADE_COST) { viewModel.onTradeMarketClicked() }
                }
                7 -> { 
                    Text("СОЗДАНИЕ ЭКИПИРОВКИ", color = Color.White, fontSize = 18.sp)
                    Text("Броня: ${state.gearLevel} | Оружие: ${state.weaponLevel} | Щит: ${state.armorLevel}", color = Color.LightGray, fontSize = 12.sp)
                    Spacer(Modifier.height(16.dp))
                    GameButton("СОЗДАТЬ ЭКИПИРОВКУ (${GameConfig.GEAR_CRAFT_COST.toInt()})", Color(0xFF8E24AA), enabled = state.resources.scrap >= GameConfig.GEAR_CRAFT_COST) { viewModel.onCraftGearClicked() }
                }
                8 -> { /* Мета (Престиж, Ачивки) */ }
                9 -> { 
                    Text("ШТАБ: УР. ${state.hqLevel}", color = Color.White, fontSize = 18.sp)
                    GameButton("УЛУЧШИТЬ ШТАБ (${GameConfig.HQ_UPGRADE_COST.toInt()})", Color(0xFF1976D2), enabled = state.resources.scrap >= GameConfig.HQ_UPGRADE_COST) { viewModel.onUpgradeHQClicked() }
                }
            }
        }

        Surface(color = Color(0xFF1A1D29), modifier = Modifier.fillMaxWidth()) {
            Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 12.sp, modifier = Modifier.padding(12.dp), textAlign = TextAlign.Center)
        }
    }
}

@Composable
fun GameButton(text: String, color: Color, enabled: Boolean, onClick: () -> Unit) {
    Button(onClick = onClick, enabled = enabled, modifier = Modifier.fillMaxWidth().height(48.dp), shape = RoundedCornerShape(8.dp), colors = ButtonDefaults.buttonColors(containerColor = color, disabledContainerColor = Color.DarkGray)) {
        Text(text, fontSize = 12.sp, fontWeight = FontWeight.Bold, color = Color.White)
    }
}
