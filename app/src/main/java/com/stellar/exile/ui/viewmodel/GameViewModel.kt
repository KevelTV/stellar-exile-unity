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
            val loaded = repo.loadGame()
            if (loaded == null) {
                // Стартовые герои, если игры нет
                adapter.updateState(GameState(
                    heroes = listOf(
                        com.stellar.exile.domain.model.Hero(1, "Капитан Вэнс", 1, 1, isUnlocked = true),
                        com.stellar.exile.domain.model.Hero(2, "Снайпер Векс", 2, 2, isUnlocked = true),
                        com.stellar.exile.domain.model.Hero(3, "Танк Брол", 2, 2, isUnlocked = true),
                        com.stellar.exile.domain.model.Hero(4, "Хакер Ноль", 3, 3, isUnlocked = true),
                        com.stellar.exile.domain.model.Hero(5, "Кибер-самурай Акира", 3, 3, isUnlocked = true)
                    )
                ))
            } else {
                adapter.updateState(loaded)
            }
            startSimulation() 
        } 
    }
    fun saveGame() { viewModelScope.launch { repo.saveGame(adapter.state.value) } }
    
    fun onAttackEnemyClicked() { adapter.processCommand(AttackEnemyCommand()); saveGame() }
    fun onUpgradeReactorClicked() { adapter.processCommand(UpgradeReactorCommand()); saveGame() }
    fun onResetHeroClicked(heroId: Int) { adapter.processCommand(ResetHeroCommand(heroId)); saveGame() }
    fun onAssignToTrainingSlotClicked(heroId: Int) { adapter.processCommand(AssignToTrainingSlotCommand(heroId)); saveGame() }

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
