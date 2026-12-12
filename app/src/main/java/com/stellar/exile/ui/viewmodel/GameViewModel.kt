package com.stellar.exile.ui.viewmodel
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.stellar.exile.core.GameConfig
import com.stellar.exile.data.repository.GameRepository
import com.stellar.exile.domain.adapter.LocalGameAdapter
import com.stellar.exile.domain.command.AddFuelCommand
import com.stellar.exile.domain.command.BuildModuleCommand
import com.stellar.exile.domain.model.GameState
import kotlinx.coroutines.Job
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
class GameViewModel(private val repo: GameRepository) : ViewModel() {
    private val adapter = LocalGameAdapter()
    val gameState: StateFlow<GameState> = adapter.state
    private var tickJob: Job? = null
    fun loadGame() { viewModelScope.launch { repo.loadGame()?.let { adapter.updateState(it) }; startSimulation() } }
    fun saveGame() { viewModelScope.launch { repo.saveGame(adapter.state.value) } }
    fun onAddFuelClicked() { adapter.processCommand(AddFuelCommand()); saveGame() }
    fun onBuildModuleClicked() { adapter.processCommand(BuildModuleCommand()); saveGame() }
    private fun startSimulation() {
        tickJob?.cancel()
        tickJob = viewModelScope.launch { while (true) {
            delay(GameConfig.TICK_INTERVAL_MS)
            val c = adapter.state.value
            if (c.isReactorOnline && c.energy > 0f) {
                val ne = (c.energy - GameConfig.BASE_ENERGY_CONSUMPTION).coerceAtLeast(0f)
                adapter.updateState(c.copy(energy = ne, isGameOver = ne <= 0f))
            }
        } }
    }
    override fun onCleared() { super.onCleared(); saveGame(); tickJob?.cancel() }
}
