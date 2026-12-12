package com.stellar.exile.ui.screen

import androidx.compose.foundation.layout.*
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
import com.stellar.exile.ui.components.*
import com.stellar.exile.ui.viewmodel.GameViewModel
import kotlinx.coroutines.delay

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState, onRestart: () -> Unit) {
    var selectedTab by remember { mutableIntStateOf(0) }
    var damageTrigger by remember { mutableIntStateOf(0) }
    var lastDamage by remember { mutableIntStateOf(0) }
    var shakeTrigger by remember { mutableIntStateOf(0) }

    // Отслеживаем изменение HP босса для триггера анимаций
    var prevHp by remember { mutableStateOf(state.currentEnemy.hp) }
    LaunchedEffect(state.currentEnemy.hp) {
        if (state.currentEnemy.hp < prevHp) {
            lastDamage = prevHp - state.currentEnemy.hp
            damageTrigger++
            shakeTrigger++
        }
        prevHp = state.currentEnemy.hp
    }

    SpaceBackground {
        ScreenShake(trigger = shakeTrigger) {
            Column(modifier = Modifier.fillMaxSize()) {
                // HUD
                Surface(color = Color(0xFF1A1D29).copy(alpha = 0.8f), shadowElevation = 8.dp) {
                    Row(modifier = Modifier.fillMaxWidth().padding(8.dp), horizontalArrangement = Arrangement.SpaceBetween) {
                        Text("БР: ${state.battleRating}", color = Color.Magenta, fontSize = 14.sp, fontWeight = FontWeight.Bold)
                        Text("🪙 ${state.resources.gold}", color = Color(0xFFFFB300), fontSize = 12.sp)
                        Text("💎 ${state.resources.crystals}", color = Color.Cyan, fontSize = 12.sp)
                    }
                }

                Column(modifier = Modifier.weight(1f).padding(16.dp), horizontalAlignment = Alignment.CenterHorizontally) {
                    if (selectedTab == 0) {
                        Spacer(Modifier.height(32.dp))
                        // Враг и урон
                        Box(contentAlignment = Alignment.Center) {
                            Text(state.currentEnemy.name, color = Color.Red, fontSize = 24.sp, fontWeight = FontWeight.Bold)
                            // Всплывающий урон
                            FloatingDamage(damage = lastDamage, trigger = damageTrigger)
                        }
                        
                        Spacer(Modifier.height(16.dp))
                        
                        // Полоска HP с анимацией
                        val animatedHp by animateFloatAsState(
                            targetValue = state.currentEnemy.hp.toFloat() / (500f + state.reactorLevel * 100),
                            animationSpec = tween(500), label = "hp"
                        )
                        LinearProgressIndicator(
                            progress = { animatedHp },
                            modifier = Modifier.fillMaxWidth().height(24.dp),
                            color = Color.Red,
                            trackColor = Color.DarkGray
                        )

                        Spacer(Modifier.height(32.dp))
                        
                        // Кнопка с физикой
                        AnimatedButton("АТАКОВАТЬ", Color(0xFFE53935)) {
                            viewModel.onAttackEnemyClicked()
                        }
                        
                        Spacer(Modifier.height(16.dp))
                        AnimatedButton("УЛУЧШИТЬ РЕАКТОР", Color(0xFF1E88E5)) {
                            viewModel.onUpgradeReactorClicked()
                        }
                    }
                }

                // ЛОГ
                Surface(color = Color(0xFF1A1D29).copy(alpha = 0.9f), modifier = Modifier.fillMaxWidth()) {
                    Text(state.logMessage, color = Color(0xFF00E5FF), fontSize = 12.sp, modifier = Modifier.padding(12.dp))
                }
            }
        }
    }
}
