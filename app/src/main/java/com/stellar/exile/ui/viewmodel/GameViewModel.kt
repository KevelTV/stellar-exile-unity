package com.stellar.exile.ui.viewmodel
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.stellar.exile.core.GameConfig
import com.stellar.exile.data.repository.GameRepository
import com.stellar.exile.domain.adapter.LocalGameAdapter
import com.stellar.exile.domain.command.*
import com.stellar.exile.domain.model.GameState
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import kotlin.random.Random

class GameViewModel(private val repo: GameRepository) : ViewModel() {
    private val adapter = LocalGameAdapter()
    val gameState: StateFlow<GameState> = adapter.state
    private var tickCount = 0

    fun loadGame() { viewModelScope.launch { repo.loadGame()?.let { adapter.updateState(it) }; startSimulation() } }
    fun saveGame() { viewModelScope.launch { repo.saveGame(adapter.state.value) } }
    
    fun onAttackBossClicked() { adapter.processCommand(AttackBossCommand()); saveGame() }
    fun onAttackWorldEventClicked() { adapter.processCommand(AttackWorldEventCommand()); saveGame() }
    fun onSwitchFactionClicked(id: Int) { adapter.processCommand(SwitchFactionCommand(id)); saveGame() }

    private fun startSimulation() {
        viewModelScope.launch { 
            while (true) {
                delay(1000)
                tickCount++
                val c = adapter.state.value
                
                // Спавн мирового события раз в 300 секунд (5 минут)
                if (tickCount % 300 == 0 && !c.worldEventActive) {
                    val eventName = GameConfig.WORLD_EVENTS.random()
                    adapter.updateState(c.copy(
                        worldEventActive = true, worldEventName = eventName,
                        worldEventHp = 5000 + c.battleRating * 100, worldEventMaxHp = 5000 + c.battleRating * 100,
                        logMessage = "ВНИМАНИЕ! МИРОВОЕ СОБЫТИЕ: $eventName"
                    ))
                } else if (!c.isGameOver) {
                    adapter.updateState(c.copy(
                        resources = c.resources.copy(scrap = c.resources.scrap + (1f + c.modulesBuilt * 0.5f))
                    ))
                }
            } 
        }
    }
}
