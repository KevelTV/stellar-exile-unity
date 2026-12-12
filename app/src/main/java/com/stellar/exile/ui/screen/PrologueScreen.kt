package com.stellar.exile.ui.screen

import androidx.compose.animation.core.*
import androidx.compose.foundation.BorderStroke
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
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.window.Dialog
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.ui.viewmodel.GameViewModel

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState) {
    var selectedTab by remember { mutableIntStateOf(0) }
    val bgColor = if (state.isGameOver) Color(0xFF3B0000) else Color(0xFF0F111A)

    // --- ОКНО КРИЗИСА ---
    if (state.crisisActive) {
        Dialog(onDismissRequest = { }) {
            Surface(shape = MaterialTheme.shapes.medium, color = Color(0xFF2B0000), border = BorderStroke(2.dp, Color.Red)) {
                Column(modifier = Modifier.padding(24.dp), horizontalAlignment = Alignment.CenterHorizontally) {
                    Text("ВНИМАНИЕ! КРИЗИС!", color = Color.Red, fontSize = 22.sp, fontWeight = FontWeight.Bold)
                    Spacer(Modifier.height(16.dp))
                    Text(text = when(state.crisisType) {
                            1 -> "Утечка радиации!\nЦена: 20 Энергии."
                            2 -> "Бунт!\nЦена: 10 Лома."
                            else -> "Мародеры!\nЦена: 30 Лома."
                        }, color = Color.White, textAlign = TextAlign.Center)
                    Spacer(Modifier.height(16.dp))
                    Text("Время: ${state.crisisTimer} сек.", color = Color.Yellow)
                    Spacer(Modifier.height(24.dp))
                    Button(onClick = { viewModel.onResolveCrisisClicked() }, colors = ButtonDefaults.buttonColors(containerColor = Color.Red)) {
                        Text("РЕШИТЬ")
                    }
                }
            }
        }
    }

    // --- ОКНО ФИНАЛА ---
    if (state.isGameWon && !state.storyChoiceMade) {
        Dialog(onDismissRequest = { }) {
            Surface(shape = MaterialTheme.shapes.medium, color = Color(0xFF1A1D29), border = BorderStroke(2.dp, Color.Cyan)) {
                Column(modifier = Modifier.padding(24.dp), horizontalAlignment = Alignment.CenterHorizontally) {
                    Text("СИГНАЛ ИЗ ГЛУБИНЫ", color = Color.Cyan, fontSize = 22.sp, fontWeight = FontWeight.Bold)
                    Spacer(Modifier.height(16.dp))
                    Text("Колония построена. Мы нашли источник сигнала. Но он влияет на нас. Что выберет Совет?", color = Color.White, textAlign = TextAlign.Center)
                    Spacer(Modifier.height(24.dp))
                    Button(onClick = { viewModel.onStoryChoiceClicked(1) }, modifier = Modifier.fillMaxWidth(), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF43A047))) {
                        Text("ПУТЬ НАУКИ (Лечим заражение)")
                    }
                    Spacer(Modifier.height(8.dp))
                    Button(onClick = { viewModel.onStoryChoiceClicked(2) }, modifier = Modifier.fillMaxWidth(), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFFE53935))) {
                        Text("ПУТЬ ДИКТАТУРЫ (Энергия)")
                    }
                }
            }
        }
    }

    Column(modifier = Modifier.fillMaxSize().background(bgColor).padding(16.dp), horizontalAlignment = Alignment.CenterHorizontally) {
        Spacer(Modifier.height(32.dp))
        Text("Stellar Exile", color = Color.White, fontSize = 24.sp, fontWeight = FontWeight.Bold)
        
        Spacer(Modifier.height(8.dp))
        Row(horizontalArrangement = Arrangement.SpaceBetween, modifier = Modifier.fillMaxWidth()) {
            Text("ТОПЛО: ${state.resources.fuel.toInt()}", color = Color.Yellow, fontSize = 12.sp)
            Text("ЛОМ: ${state.resources.scrap.toInt()}", color = Color(0xFFB0BEC5), fontSize = 12.sp)
            Text("O2: ${state.resources.oxygen.toInt()}%", color = Color(0xFF81D4FA), fontSize = 12.sp)
            Text("АРТ: ${state.resources.artifacts}", color = Color(0xFFFFD54F), fontSize = 12.sp)
        }

        Spacer(Modifier.height(16.dp))
        LinearProgressIndicator(
            progress = { state.energy / GameConfig.MAX_ENERGY },
            modifier = Modifier.fillMaxWidth().height(12.dp),
            color = if (state.energy < 20) Color.Red else Color.Cyan, trackColor = Color.DarkGray
        )

        Spacer(Modifier.height(16.dp))
        TabRow(selectedTabIndex = selectedTab, containerColor = Color.Transparent) {
            Tab(selected = selectedTab == 0, onClick = { selectedTab = 0 }) { Text("БАЗА", color = Color.White, fontSize = 11.sp) }
            Tab(selected = selectedTab == 1, onClick = { selectedTab = 1 }) { Text("ПОХОД", color = Color.White, fontSize = 11.sp) }
            Tab(selected = selectedTab == 2, onClick = { selectedTab = 2 }) { Text("PvP", color = Color.White, fontSize = 11.sp) }
            Tab(selected = selectedTab == 3, onClick = { selectedTab = 3 }) { Text("ГЕРОИ", color = Color.White, fontSize = 11.sp) }
        }

        Spacer(Modifier.height(16.dp))

        Column(modifier = Modifier.weight(1f).verticalScroll(rememberScrollState()), horizontalAlignment = Alignment.CenterHorizontally) {
            when (selectedTab) {
                0 -> {
                    Text("МОДУЛИ: ${state.modulesBuilt} / ${GameConfig.WIN_CONDITION_MODULES}", color = Color.White, fontSize = 20.sp)
                    Spacer(Modifier.height(24.dp))
                    Button(onClick = { viewModel.onAddFuelClicked() }, enabled = state.resources.fuel > 0 && !state.isGameOver, modifier = Modifier.fillMaxWidth().height(50.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFFE53935))) {
                        Text(if (state.isReactorOnline) "ТОПЛИВО" else "ЗАПУСТИТЬ", fontSize = 14.sp)
                    }
                    Spacer(Modifier.height(8.dp))
                    Button(onClick = { viewModel.onBuildModuleClicked() }, enabled = state.resources.scrap >= GameConfig.BUILD_COST && !state.isGameOver, modifier = Modifier.fillMaxWidth().height(50.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF1E88E5))) {
                        Text("КУПОЛ (${GameConfig.BUILD_COST.toInt()})", fontSize = 14.sp)
                    }
                    Spacer(Modifier.height(8.dp))
                    Button(onClick = { viewModel.onCraftFilterClicked() }, enabled = state.resources.scrap >= GameConfig.CRAFT_COST && !state.isGameOver, modifier = Modifier.fillMaxWidth().height(50.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF00897B))) {
                        Text("ФИЛЬТР (-20% Заразы, ${GameConfig.CRAFT_COST.toInt()} лома)", fontSize = 12.sp)
                    }
                }
                1 -> {
                    Text("СЕКТОР 4", color = Color.Gray)
                    Spacer(Modifier.height(16.dp))
                    if (state.isExpeditionActive) {
                        Text("В пути: ${state.expeditionTimeLeft} сек.", color = Color.Cyan, fontSize = 18.sp)
                        Spacer(Modifier.height(16.dp))
                        CircularProgressIndicator(color = Color.Cyan)
                    } else {
                        Button(onClick = { viewModel.onStartExpeditionClicked() }, enabled = state.resources.oxygen >= 10f && !state.isGameOver, modifier = Modifier.fillMaxWidth().height(50.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF43A047))) {
                            Text("ВЫЛЕТ (10 O2)")
                        }
                    }
                }
                2 -> {
                    Text("РЕЙД НА СОСЕДНЮЮ КОЛОНИЮ", color = Color.White, fontSize = 16.sp)
                    Spacer(Modifier.height(16.dp))
                    Text("Забрать ресурсы у врага.\nСтоимость: 30 лома.", color = Color.Gray, fontSize = 12.sp)
                    Spacer(Modifier.height(24.dp))
                    Button(onClick = { viewModel.onRaidClicked() }, enabled = state.resources.scrap >= GameConfig.RAID_COST && !state.isGameOver, modifier = Modifier.fillMaxWidth().height(50.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFFD32F2F))) {
                        Text("АТАКОВАТЬ")
                    }
                }
                3 -> {
                    Text("СПЕЦИАЛИСТЫ", color = Color.White, fontSize = 20.sp)
                    Spacer(Modifier.height(8.dp))
                    Text("Инженеры: ${state.engineerCount} | Учёные: ${state.scientistCount} | Пилоты: ${state.pilotCount}", color = Color.LightGray, fontSize = 14.sp, textAlign = TextAlign.Center)
                    Spacer(Modifier.height(24.dp))
                    Button(onClick = { viewModel.onHireHeroClicked() }, enabled = state.resources.scrap >= GameConfig.HIRE_COST && !state.isGameOver, modifier = Modifier.fillMaxWidth().height(50.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFF8E24AA))) {
                        Text("НАНЯТЬ (${GameConfig.HIRE_COST.toInt()} лома)")
                    }
                }
            }
        }

        Spacer(Modifier.height(8.dp))
        Surface(color = Color(0xFF1A1D29), modifier = Modifier.fillMaxWidth().height(60.dp), shape = MaterialTheme.shapes.medium) {
            Box(contentAlignment = Alignment.Center, modifier = Modifier.padding(8.dp)) {
                Text(text = state.logMessage, color = Color(0xFF00E5FF), fontSize = 12.sp, textAlign = TextAlign.Center)
            }
        }
    }
}
