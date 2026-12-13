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

    fun loadGame() { 
        viewModelScope.launch { 
            adapter.updateState(repo.loadGame() ?: GameState())
            startSimulation() 
        } 
    }
    fun saveGame() { viewModelScope.launch { repo.saveGame(adapter.state.value) } }
    
    fun onAttackEnemyClicked() { adapter.processCommand(AttackEnemyCommand()); saveGame() }
    fun onUpgradeReactorClicked() { adapter.processCommand(UpgradeReactorCommand()); saveGame() }
    fun onSendGiftClicked() { adapter.processCommand(SendGiftCommand()); saveGame() }
    fun onRequestLikeClicked() { adapter.processCommand(RequestLikeCommand()); saveGame() }
    fun onNextDayClicked() { adapter.processCommand(NextDayCommand()); saveGame() }

    private fun startSimulation() {
        viewModelScope.launch { 
            while (true) {
                delay(1000)
                val c = adapter.state.value
                adapter.updateState(c.copy(resources = c.resources.copy(scrap = c.resources.scrap + 10f)))
            } 
        }
    }
}
