package com.stellar.exile.ui.screen

import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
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
    // Состояние для модальных окон быстрых действий (заглушки)
    var showQuickActionDialog by remember { mutableStateOf<String?>(null) }

    // Модалка для быстрых действий
    if (showQuickActionDialog != null) {
        AlertDialog(
            onDismissRequest = { showQuickActionDialog = null },
            title = { Text(showQuickActionDialog ?: "") },
            text = { Text("Эта функция будет доступна в следующем обновлении (или реализована позже).") },
            confirmButton = { Button(onClick = { showQuickActionDialog = null }) { Text("ОК") } }
        )
    }

    Column(modifier = Modifier.fillMaxSize().background(Color(0xFF0A0C10))) {
        
        // === ЗОНА 1: ВЕРХНИЙ HUD ===
        Surface(color = Color(0xFF141824), shadowElevation = 4.dp) {
            Row(
                modifier = Modifier.fillMaxWidth().padding(horizontal = 8.dp, vertical = 6.dp),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Box(modifier = Modifier.size(32.dp).background(Color(0xFF2A3A5A), shape = MaterialTheme.shapes.small), contentAlignment = Alignment.Center) {
                        Text("👤", fontSize = 16.sp)
                    }
                    Spacer(Modifier.width(8.dp))
                    Column {
                        Text("КОМАНДОР", color = Color.White, fontSize = 10.sp, fontWeight = FontWeight.Bold)
                        Text("БР: ${state.battleRating}", color = Color(0xFF00E5FF), fontSize = 9.sp)
                    }
                }
                
                Row(horizontalArrangement = Arrangement.spacedBy(10.dp)) {
                    Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 11.sp, fontWeight = FontWeight.Bold)
                    Text("⚙ ${state.resources.scrap.toInt()}", color = Color(0xFFB0BEC5), fontSize = 11.sp, fontWeight = FontWeight.Bold)
                    Text("💎 ${state.resources.crystals}", color = Color(0xFF00E5FF), fontSize = 11.sp, fontWeight = FontWeight.Bold)
                }
            }
        }

        // === ЗОНА 2 + 3: ЛЕВАЯ ПАНЕЛЬ и ЦЕНТР ===
        Row(modifier = Modifier.weight(1f)) {
            // Левая панель быстрых действий
            Column(
                modifier = Modifier.width(48.dp).fillMaxHeight().background(Color(0xFF141824).copy(alpha = 0.5f)).padding(vertical = 8.dp),
                horizontalAlignment = Alignment.CenterHorizontally,
                verticalArrangement = Arrangement.spacedBy(12.dp)
            ) {
                // Обработчики кликов добавлены
                QuickActionButton("🏗️") { showQuickActionDialog = "Строительство" }
                QuickActionButton("🔬") { showQuickActionDialog = "Исследования" }
                QuickActionButton("🎁") { showQuickActionDialog = "Награды" }
                QuickActionButton("📜") { showQuickActionDialog = "Квесты" }
            }

            // Центральная часть (вкладки)
            Column(modifier = Modifier.weight(1f).fillMaxHeight()) {
                Box(modifier = Modifier.weight(1f).padding(8.dp)) {
                    when (selectedTab) {
                        0 -> CityTab(state, viewModel)
                        1 -> HeroesTab(state, viewModel)
                        2 -> ArmyTab(state, viewModel)
                    }
                }
            }
        }

        // === ЗОНА 4: НИЖНЯЯ НАВИГАЦИЯ (Вкладки) ===
        Surface(color = Color(0xFF141824), shadowElevation = 8.dp) {
            Row(modifier = Modifier.fillMaxWidth().height(56.dp), horizontalArrangement = Arrangement.SpaceEvenly, verticalAlignment = Alignment.CenterVertically) {
                // Обработчики кликов добавлены
                NavButton("🏙️", "ГОРОД", selectedTab == 0) { selectedTab = 0 }
                NavButton("🦸", "ГЕРОИ", selectedTab == 1) { selectedTab = 1 }
                NavButton("⚔️", "АРМИЯ", selectedTab == 2) { selectedTab = 2 }
            }
        }

        // Лог
        Surface(color = Color(0xFF0A0C10), modifier = Modifier.fillMaxWidth()) {
            Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 9.sp, modifier = Modifier.padding(6.dp), maxLines = 1)
        }
    }
}

// --- КОМПОНЕНТЫ С КЛИКАМИ ---

@Composable
fun QuickActionButton(icon: String, onClick: () -> Unit) {
    Box(
        modifier = Modifier
            .size(36.dp)
            .background(Color(0xFF1E2433), shape = MaterialTheme.shapes.small)
            .padding(4.dp)
            .clickable { onClick() }, // <--- ДОБАВЛЕН КЛИК
        contentAlignment = Alignment.Center
    ) {
        Text(icon, fontSize = 16.sp)
    }
}

@Composable
fun NavButton(icon: String, label: String, isSelected: Boolean, onClick: () -> Unit) {
    Column(
        horizontalAlignment = Alignment.CenterHorizontally,
        modifier = Modifier
            .padding(4.dp)
            .clickable { onClick() } // <--- ДОБАВЛЕН КЛИК
    ) {
        Text(icon, fontSize = 18.sp, color = if (isSelected) Color(0xFF00E5FF) else Color.Gray)
        Text(label, fontSize = 8.sp, color = if (isSelected) Color(0xFF00E5FF) else Color.Gray)
    }
}

// --- ВКЛАДКИ (Логика кнопок) ---

@Composable
fun CityTab(state: GameState, viewModel: GameViewModel) {
    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxSize().verticalScroll(rememberScrollState())) {
        Text("РЕАКТОР СИНГУЛЯРНОСТИ", color = Color(0xFF00E5FF), fontSize = 12.sp, fontWeight = FontWeight.Bold)
        Text("УРОВЕНЬ ${state.reactorLevel}", color = Color.White, fontSize = 20.sp, fontWeight = FontWeight.Black)
        Spacer(Modifier.height(8.dp))
        
        Box(modifier = Modifier.fillMaxWidth().height(140.dp).background(Color(0xFF1E2433), shape = MaterialTheme.shapes.medium), contentAlignment = Alignment.Center) {
            Text("🏙️ ВИЗУАЛИЗАЦИЯ ГОРОДА", color = Color.Gray, fontSize = 12.sp)
        }
        
        Spacer(Modifier.height(12.dp))
        Button(onClick = { viewModel.onUpgradeReactorClicked() }, modifier = Modifier.fillMaxWidth().height(44.dp), shape = MaterialTheme.shapes.small) {
            Text("УЛУЧШИТЬ РЕАКТОР (${state.resources.scrap.toInt()} ⚙)")
        }
        Spacer(Modifier.height(8.dp))
        Button(onClick = { viewModel.onAttackEnemyClicked() }, modifier = Modifier.fillMaxWidth().height(44.dp), colors = ButtonDefaults.buttonColors(containerColor = Color(0xFFB71C1C)), shape = MaterialTheme.shapes.small) {
            Text("АТАКОВАТЬ (${state.currentEnemy.name})")
        }
    }
}

@Composable
fun HeroesTab(state: GameState, viewModel: GameViewModel) {
    Column(modifier = Modifier.fillMaxSize().verticalScroll(rememberScrollState())) {
        Text("ГЕРОИ", color = Color.White, fontSize = 16.sp, fontWeight = FontWeight.Bold)
        Spacer(Modifier.height(8.dp))
        state.heroes.forEach { hero ->
            Card(modifier = Modifier.fillMaxWidth().padding(vertical = 2.dp), colors = CardDefaults.cardColors(containerColor = Color(0xFF1E2433))) {
                Row(modifier = Modifier.padding(8.dp).fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween, verticalAlignment = Alignment.CenterVertically) {
                    Column {
                        Text(hero.name, color = Color.White, fontSize = 12.sp, fontWeight = FontWeight.Bold)
                        Text("Ур. ${hero.level}", color = Color(0xFF00E5FF), fontSize = 10.sp)
                    }
                    Row(horizontalArrangement = Arrangement.spacedBy(4.dp)) {
                        Button(onClick = { viewModel.onResetHeroClicked(hero.id) }, enabled = hero.level > 1, modifier = Modifier.height(28.dp), contentPadding = PaddingValues(horizontal = 8.dp)) {
                            Text("СБРОС", fontSize = 8.sp)
                        }
                        Button(onClick = { viewModel.onAssignToTrainingSlotClicked(hero.id) }, enabled = !hero.isInTrainingSlot, modifier = Modifier.height(28.dp), contentPadding = PaddingValues(horizontal = 8.dp)) {
                            Text("В СЛОТ", fontSize = 8.sp)
                        }
                    }
                }
            }
        }
    }
}

@Composable
fun ArmyTab(state: GameState, viewModel: GameViewModel) {
    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxSize()) {
        Text("АРМИЯ", color = Color.White, fontSize = 16.sp, fontWeight = FontWeight.Bold)
        Spacer(Modifier.height(16.dp))
        Text("Экзо-скелеты: ${state.army.exoskeletons}", color = Color(0xFFB0BEC5), fontSize = 12.sp)
        Text("Штурмовики: ${state.army.strikers}", color = Color(0xFFB0BEC5), fontSize = 12.sp)
        Text("Дроны: ${state.army.drones}", color = Color(0xFFB0BEC5), fontSize = 12.sp)
    }
}
