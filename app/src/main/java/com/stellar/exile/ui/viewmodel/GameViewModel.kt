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
    
    fun onAttackEnemyClicked() { adapter.processCommand(AttackEnemyCommand()); saveGame() }
    fun onUpgradeReactorClicked() { adapter.processCommand(UpgradeReactorCommand()); saveGame() }
    fun onBearAttackClicked() { adapter.processCommand(AttackBearCommand()); saveGame() } // Если есть
    fun onSpinWheelClicked() { adapter.processCommand(SpinWheelCommand(0)); saveGame() } // Если есть

    private fun startSimulation() {
        viewModelScope.launch { 
            while (true) {
                delay(1000)
                tickCount++
                val c = adapter.state.value
                
                // Проверяем, что игра не окончена (используем energy, так как isGameOver убран)
                if (c.energy > 0) {
                    if (c.activeEvent != GameConfig.EVENT_NONE) {
                        val newTimer = c.eventTimer - 1
                        if (newTimer <= 0) {
                            adapter.updateState(c.copy(activeEvent = 0, eventTimer = 0, logMessage = "Ивент завершен."))
                        } else {
                            adapter.updateState(c.copy(eventTimer = newTimer))
                        }
                    } else if (tickCount % 30 == 0) {
                        val event = Random.nextInt(1, 9)
                        adapter.updateState(c.copy(activeEvent = event, eventTimer = 60, logMessage = "НОВЫЙ ИВЕНТ: ${GameConfig.getEventName(event)}"))
                    } else {
                        adapter.updateState(c.copy(resources = c.resources.copy(gold = c.resources.gold + 5)))
                    }
                }
            } 
        }
    }
}
