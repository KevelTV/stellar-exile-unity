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
    
    // Заглушки для кнопок UI, чтобы сборка прошла
    fun onAttackEnemyClicked() { adapter.processCommand(AttackEnemyCommand()); saveGame() }
    fun onUpgradeReactorClicked() { adapter.processCommand(UpgradeReactorCommand()); saveGame() }
    fun onBearAttack() { /* Логика Ивента */ }
    fun onWheelSpin(heroId: Int) { /* Логика Ивента */ }
    fun onAsteroidDefend() { /* Логика Ивента */ }
    fun onSvSAttack() { /* Логика Ивента */ }
    fun onMeteorAction() { /* Логика Ивента */ }
    fun onGoldRushAction() { /* Логика Ивента */ }
    fun onSwarmAction() { /* Логика Ивента */ }
    fun onDonate() { /* Логика Ивента */ }

    private fun startSimulation() {
        viewModelScope.launch { 
            while (true) {
                delay(1000)
                tickCount++
                val c = adapter.state.value
                if (c.energy > 0) {
                    adapter.updateState(c.copy(resources = c.resources.copy(gold = c.resources.gold + 5)))
                }
            } 
        }
    }
}
