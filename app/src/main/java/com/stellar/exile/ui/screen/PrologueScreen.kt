package com.stellar.exile.ui.screen

import androidx.compose.animation.core.*
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.window.Dialog
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.ui.components.IconFuel
import com.stellar.exile.ui.components.IconOxygen
import com.stellar.exile.ui.components.IconScrap
import com.stellar.exile.ui.viewmodel.GameViewModel

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState) {
    var selectedTab by remember { mutableIntStateOf(0) }
    val bgColor = if (state.isGameOver) Color(0xFF3B0000) else Color(0xFF0F111A)

    // Окна Кризиса и Финала остаются без изменений (скрыты для краткости, они уже есть в прошлом коде)
    
    Column(modifier = Modifier.fillMaxSize().background(bgColor)) {
        
        // ВЕРХНИЙ HUD (Панель ресурсов)
        Surface(color = Color(0xFF1A1D29), shadowElevation = 8.dp) {
            Row(
                modifier = Modifier.fillMaxWidth().padding(horizontal = 12.dp, vertical = 8.dp),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                ResourceItem(icon = { IconFuel() }, value = "${state.resources.fuel.toInt()}")
                ResourceItem(icon = { IconScrap() }, value = "${state.resources.scrap.toInt()}")
                ResourceItem(icon = { IconOxygen() }, value = "${state.resources.oxygen.toInt()}%")
                ResourceItem(icon = { Text("☣", color = Color.Magenta) }, value = "${state.resources.infection.toInt()}%")
            }
        }

        // ЗАГОЛОВОК И ЭНЕРГИЯ
        Column(modifier = Modifier.padding(16.dp), horizontalAlignment = Alignment.CenterHorizontally) {
            Text("СТАНЦИЯ «ОВЕРЛОРД»", color = Color.Gray, fontSize = 12.sp, letterSpacing = 2.sp)
            Spacer(Modifier.height(4.dp))
            Row(verticalAlignment = Alignment.CenterVertically) {
                Text("ЭНЕРГИЯ: ${state.energy.toInt()}", color = if (state.energy < 20) Color.Red else Color.Cyan, fontSize = 20.sp, fontWeight = FontWeight.Bold)
            }
            Spacer(Modifier.height(8.dp))
            LinearProgressIndicator(
                progress = { state.energy / GameConfig.MAX_ENERGY },
                modifier = Modifier.fillMaxWidth().height(8.dp).clip(RoundedCornerShape(4.dp)),
                color = if (state.energy < 20) Color.Red else Color.Cyan, 
                trackColor = Color.Black
            )
        }

        // ВКЛАДКИ
        TabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent, contentColor = Color.Cyan) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БАЗА", fontSize = 11.sp, fontWeight = FontWeight.Bold) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("ПОХОД", fontSize = 11.sp, fontWeight = FontWeight.Bold) }
            Tab(selected = selectedTab == 2, onClick = { selectedTab = 2 }) { Text("PvP", fontSize = 11.sp, fontWeight = FontWeight.Bold) }
            Tab(selected = selectedTab == 3, onClick = { selectedTab = 3 }) { Text("ГЕРОИ", fontSize = 11.sp, fontWeight = FontWeight.Bold) }
        }

        // КОНТЕНТ
        Column(modifier = Modifier.weight(1f).padding(16.dp).verticalScroll(rememberScrollState()), horizontalAlignment = Alignment.CenterHorizontally) {
            when (selectedTab) {
                0 -> {
                    Text("МОДУЛИ: ${state.modulesBuilt} / ${GameConfig.WIN_CONDITION_MODULES}", color = Color.White, fontSize = 18.sp, fontWeight = FontWeight.Bold)
                    Spacer(Modifier.height(24.dp))
                    GameButton("ЗАПУСТИТЬ РЕАКТОР", Color(0xFFE53935), enabled = state.resources.fuel > 0 && !state.isGameOver) { viewModel.onAddFuelClicked() }
                    Spacer(Modifier.height(12.dp))
                    GameButton("ПОСТРОИТЬ КУПОЛ (${GameConfig.BUILD_COST.toInt()})", Color(0xFF1E88E5), enabled = state.resources.scrap >= GameConfig.BUILD_COST && !state.isGameOver) { viewModel.onBuildModuleClicked() }
                    Spacer(Modifier.height(12.dp))
                    GameButton("СОЗДАТЬ ФИЛЬТРЫ (${GameConfig.CRAFT_COST.toInt()})", Color(0xFF00897B), enabled = state.resources.scrap >= GameConfig.CRAFT_COST && !state.isGameOver) { viewModel.onCraftFilterClicked() }
                }
                1 -> {
                    GameButton("ОТПРАВИТЬ ЭКСПЕДИЦИЮ (10 O2)", Color(0xFF43A047), enabled = !state.isExpeditionActive && state.resources.oxygen >= 10f && !state.isGameOver) { viewModel.onStartExpeditionClicked() }
                    if (state.isExpeditionActive) {
                        Spacer(Modifier.height(16.dp))
                        CircularProgressIndicator(color = Color.Cyan)
                        Text("В пути: ${state.expeditionTimeLeft} сек.", color = Color.Cyan, modifier = Modifier.padding(top = 8.dp))
                    }
                }
                2 -> {
                    GameButton("РЕЙД НА ВРАГА (${GameConfig.RAID_COST.toInt()} лома)", Color(0xFFD32F2F), enabled = state.resources.scrap >= GameConfig.RAID_COST && !state.isGameOver) { viewModel.onRaidClicked() }
                }
                3 -> {
                    Text("ИНЖЕНЕРЫ: ${state.engineerCount} | УЧЁНЫЕ: ${state.scientistCount} | ПИЛОТЫ: ${state.pilotCount}", color = Color.LightGray, fontSize = 12.sp, textAlign = TextAlign.Center)
                    Spacer(Modifier.height(16.dp))
                    GameButton("НАНЯТЬ СПЕЦИАЛИСТА (${GameConfig.HIRE_COST.toInt()})", Color(0xFF8E24AA), enabled = state.resources.scrap >= GameConfig.HIRE_COST && !state.isGameOver) { viewModel.onHireHeroClicked() }
                }
            }
        }

        // НИЖНИЙ ЛОГ
        Surface(color = Color(0xFF1A1D29), modifier = Modifier.fillMaxWidth()) {
            Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 12.sp, modifier = Modifier.padding(12.dp), textAlign = TextAlign.Center)
        }
    }
}

@Composable
fun ResourceItem(icon: @Composable () -> Unit, value: String) {
    Row(verticalAlignment = Alignment.CenterVertically) {
        icon()
        Spacer(Modifier.width(4.dp))
        Text(value, color = Color.White, fontSize = 14.sp, fontWeight = FontWeight.Bold)
    }
}

@Composable
fun GameButton(text: String, color: Color, enabled: Boolean, onClick: () -> Unit) {
    Button(
        onClick = onClick,
        enabled = enabled,
        modifier = Modifier.fillMaxWidth().height(56.dp),
        shape = RoundedCornerShape(8.dp),
        colors = ButtonDefaults.buttonColors(containerColor = color, disabledContainerColor = Color.DarkGray)
    ) {
        Text(text, fontSize = 14.sp, fontWeight = FontWeight.Bold, color = Color.White)
    }
}
