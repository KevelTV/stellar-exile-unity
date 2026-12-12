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
    
    fun onAttackEnemyClicked() { adapter.processCommand(AttackEnemyCommand()); saveGame() }
    fun onUpgradeBioClicked(index: Int) { adapter.processCommand(UpgradeBioCommand(index)); saveGame() }
    fun onCaptureZoneClicked(index: Int) { adapter.processCommand(CaptureZoneCommand(index)); saveGame() }

    private fun startSimulation() {
        viewModelScope.launch { 
            while (true) {
                delay(1000)
                val c = adapter.state.value
                
                // Пассивный доход от Промзоны
                var zoneScrap = 0f
                if (c.capturedZones[0]) zoneScrap += 20f // Завод
                if (c.capturedZones[1]) zoneScrap += 10f // Реактор (в будущем топливо)
                if (c.capturedZones[2]) zoneScrap += 30f // Склад
                
                // Бонус от Биолаборатории (индекс 2 - Добыча)
                val bioScrapBonus = if (c.bioUpgrades[2]) 1.5f else 1.0f
                val baseScrap = 5f
                
                adapter.updateState(c.copy(
                    resources = c.resources.copy(scrap = c.resources.scrap + ((baseScrap + zoneScrap) * bioScrapBonus))
                ))
            } 
        }
    }
}
