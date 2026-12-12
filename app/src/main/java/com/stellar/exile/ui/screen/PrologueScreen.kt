package com.stellar.exile.ui.screen

import androidx.compose.animation.*
import androidx.compose.animation.core.tween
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
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.ui.components.*
import com.stellar.exile.ui.viewmodel.GameViewModel

@Composable
fun PrologueScreen(viewModel: GameViewModel, state: GameState, onRestart: () -> Unit) {
    var selectedTab by remember { mutableIntStateOf(0) }
    val canUpgradeReactor = state.resources.scrap >= GameConfig.REACTOR_UPGRADE_COST_BASE * state.reactorLevel
    
    var shakeTrigger by remember { mutableIntStateOf(0) }
    var floatTextTrigger by remember { mutableIntStateOf(0) }
    var floatTextContent by remember { mutableStateOf("") }

    LiveSpaceBackground {
        ScreenShake(trigger = shakeTrigger) {
            Column(modifier = Modifier.fillMaxSize()) {
                GlassPanel {
                    Row(modifier = Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween, verticalAlignment = Alignment.CenterVertically) {
                        Row(verticalAlignment = Alignment.CenterVertically) {
                            Box(modifier = Modifier.size(36.dp).clip(RoundedCornerShape(8.dp)).background(Color(0xFF1E2A3A)), contentAlignment = Alignment.Center) {
                                Text("🪐", fontSize = 18.sp)
                            }
                            Spacer(Modifier.width(8.dp))
                            Column {
                                Text("STELLAR EXILE", color = Color.White, fontSize = 12.sp, fontWeight = FontWeight.Black)
                                Text("БР: ${state.battleRating}", color = Color(0xFF00E5FF), fontSize = 10.sp)
                            }
                        }
                        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                            ShimmerResourceChip("🪙", "${state.resources.gold}", Color(0xFFFFB300))
                            ShimmerResourceChip("⚙", "${state.resources.scrap.toInt()}", Color(0xFFB0BEC5))
                        }
                    }
                }

                AnimatedContent(
                    targetState = selectedTab,
                    transitionSpec = {
                        (fadeIn(tween(300)) + slideInHorizontally { 50 }) togetherWith (fadeOut(tween(300)) + slideOutHorizontally { -50 })
                    },
                    label = "tab_transition"
                ) { targetTab ->
                    Box(modifier = Modifier.weight(1f).padding(12.dp), contentAlignment = Alignment.Center) {
                        when (targetTab) {
                            0 -> CityTab(state, viewModel, canUpgradeReactor) { 
                                shakeTrigger++
                                floatTextTrigger++
                                floatTextContent = if (canUpgradeReactor) "УЛУЧШЕНО!" else "АТАКА!"
                            }
                            1 -> HeroesTab(state, viewModel)
                        }
                        FloatingText(text = floatTextContent, color = Color(0xFFFFD54F), trigger = floatTextTrigger)
                    }
                }

                GlassPanel {
                    Row(modifier = Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceEvenly) {
                        NavTab("🏙️", "БАЗА", selectedTab == 0, canUpgradeReactor) { selectedTab = 0 }
                        NavTab("🦸", "ГЕРОИ", selectedTab == 1, false) { selectedTab = 1 }
                    }
                }
            }
        }
    }
}

@Composable
fun CityTab(state: GameState, viewModel: GameViewModel, canUpgrade: Boolean, onActionPerformed: () -> Unit) {
    Column(horizontalAlignment = Alignment.CenterHorizontally, modifier = Modifier.fillMaxSize().verticalScroll(rememberScrollState())) {
        Text("КОЛОНИЯ «ОВЕРЛОРД»", color = Color(0xFF00E5FF), fontSize = 14.sp, fontWeight = FontWeight.Bold)
        
        // ВИЗУАЛЬНЫЙ ГОРОД
        IsoCityView(reactorLevel = state.reactorLevel)
        
        Text("УР. ${state.reactorLevel}", color = Color.White, fontSize = 32.sp, fontWeight = FontWeight.Black)
        Spacer(Modifier.height(24.dp))
        
        NeonButton(
            text = if (canUpgrade) "УЛУЧШИТЬ РЕАКТОР" else "НУЖНО РЕСУРСОВ",
            gradientColors = listOf(Color(0xFF00BCD4), Color(0xFF1E88E5)), 
            enabled = canUpgrade,
            pulse = canUpgrade
        ) {
            viewModel.onUpgradeReactorClicked()
            onActionPerformed()
        }
        
        Spacer(Modifier.height(12.dp))
        NeonButton("АТАКОВАТЬ ВРАГА", listOf(Color(0xFFE53935), Color(0xFFB71C1C))) {
            viewModel.onAttackEnemyClicked()
            onActionPerformed()
        }
    }
}

@Composable
fun HeroesTab(state: GameState, viewModel: GameViewModel) {
    Column(modifier = Modifier.fillMaxSize().verticalScroll(rememberScrollState())) {
        Text("СПЕЦИАЛИСТЫ", color = Color.White, fontSize = 18.sp, fontWeight = FontWeight.Black)
        Spacer(Modifier.height(12.dp))
        state.heroes.forEach { hero ->
            HeroCard(hero.name, hero.level, hero.rarity, hero.isInTrainingSlot, {}, {})
        }
    }
}
