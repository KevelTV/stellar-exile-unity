package com.stellar.exile.ui.viewmodel
import android.content.Context
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.stellar.exile.core.GameConfig
import com.stellar.exile.data.repository.GameRepository
import com.stellar.exile.domain.adapter.LocalGameAdapter
import com.stellar.exile.domain.command.*
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.utils.HapticFeedback
import kotlinx.coroutines.Job
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import kotlin.random.Random

class GameViewModel(private val repo: GameRepository) : ViewModel() {
    private val adapter = LocalGameAdapter()
    val gameState: StateFlow<GameState> = adapter.state
    private var tickJob: Job? = null

    fun loadGame() { viewModelScope.launch { repo.loadGame()?.let { adapter.updateState(it) }; startSimulation() } }
    fun saveGame() { viewModelScope.launch { repo.saveGame(adapter.state.value) } }
    
    fun onAddFuelClicked(context: Context) { if (adapter.state.value.soundEnabled) HapticFeedback.playClickSound(); adapter.processCommand(AddFuelCommand()); saveGame() }
    fun onBuildModuleClicked(context: Context) { adapter.processCommand(BuildModuleCommand()); saveGame() }
    fun onStartExpeditionClicked() { adapter.processCommand(StartExpeditionCommand()); saveGame() }
    fun onUpgradeHQClicked() { adapter.processCommand(UpgradeHQCommand()); saveGame() }
    fun onCraftGearClicked() { adapter.processCommand(CraftGearCommand()); saveGame() }
    fun onTradeMarketClicked() { adapter.processCommand(TradeMarketCommand()); saveGame() }
    fun onActivateShieldClicked() { adapter.processCommand(ActivateShieldCommand()); saveGame() }
    fun onSendGiftClicked() { adapter.processCommand(SendGiftCommand()); saveGame() }

    fun toggleSound() { adapter.updateState(adapter.state.value.copy(soundEnabled = !adapter.state.value.soundEnabled)) }
    fun toggleVibration() { adapter.updateState(adapter.state.value.copy(vibrationEnabled = !adapter.state.value.vibrationEnabled)) }
    fun clearFloatingText() { adapter.updateState(adapter.state.value.copy(clickFloatingText = null)) }

    private fun startSimulation() {
        tickJob?.cancel()
        tickJob = viewModelScope.launch { 
            while (true) {
                delay(GameConfig.TICK_INTERVAL_MS)
                val c = adapter.state.value
                if (!c.isGameOver) {
                    var newEnergy = c.energy
                    val shieldBonus = if (c.resources.shieldActive) 1.5f else 1f
                    val hqBonus = 1f + (c.hqLevel * 0.1f)
                    val gearBonus = 1f + (c.gearLevel * 0.05f)
                    
                    var newScrap = c.resources.scrap + (GameConfig.SCRAP_PER_TICK * c.techScrapMultiplier * shieldBonus * hqBonus * gearBonus)
                    
                    if (c.isReactorOnline) {
                        val consumption = GameConfig.BASE_ENERGY_CONSUMPTION / c.techEnergyEfficiency
                        newEnergy = (c.energy - consumption).coerceAtLeast(0f)
                    }

                    // Логика ивентов и экспедиций (упрощена для скрипта)
                    
                    adapter.updateState(c.copy(
                        energy = newEnergy, 
                        resources = c.resources.copy(scrap = newScrap),
                        isGameOver = newEnergy <= 0f,
                        totalClicks = c.totalClicks + 1 // Просто для ачивки
                    ))
                }
            } 
        }
    }
    override fun onCleared() { super.onCleared(); saveGame(); tickJob?.cancel() }
}
