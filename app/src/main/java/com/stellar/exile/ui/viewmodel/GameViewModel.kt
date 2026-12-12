package com.stellar.exile.ui.viewmodel
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.stellar.exile.data.repository.GameRepository
import com.stellar.exile.domain.adapter.LocalGameAdapter
import com.stellar.exile.domain.command.*
import com.stellar.exile.domain.model.GameState
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch

class GameViewModel(private val repo: GameRepository) : ViewModel() {
    private val adapter = LocalGameAdapter()
    val gameState: StateFlow<GameState> = adapter.state

    fun loadGame() { viewModelScope.launch { repo.loadGame()?.let { adapter.updateState(it) }; startSimulation() } }
    fun saveGame() { viewModelScope.launch { repo.saveGame(adapter.state.value) } }
    
    // Обработчики новых систем
    fun onRequestLikeClicked() { adapter.processCommand(RequestLikeCommand()); saveGame() }
    fun onFightExpeditionClicked() { adapter.processCommand(FightExpeditionCommand()); saveGame() }
    fun onAdvanceDayClicked() { adapter.processCommand(AdvanceDayCommand()); saveGame() }
    fun onCompleteMissionClicked() { adapter.processCommand(CompleteMissionCommand()); saveGame() }
    fun onClearFogClicked() { adapter.processCommand(ClearFogCommand()); saveGame() }
    
    // Обработчики старых систем
    fun onAttackEnemyClicked() { adapter.processCommand(AttackEnemyCommand()); saveGame() }
    fun onUpgradeReactorClicked() { adapter.processCommand(UpgradeReactorCommand()); saveGame() }
    fun onStartDefenseClicked() { adapter.processCommand(StartDefenseCommand()); saveGame() }
    fun onDefendWaveClicked() { adapter.processCommand(DefendWaveCommand()); saveGame() }

    private fun startSimulation() {
        viewModelScope.launch { 
            while (true) {
                delay(1000)
                val c = adapter.state.value
                adapter.updateState(c.copy(resources = c.resources.copy(scrap = c.resources.scrap + 5f)))
            } 
        }
    }
}
