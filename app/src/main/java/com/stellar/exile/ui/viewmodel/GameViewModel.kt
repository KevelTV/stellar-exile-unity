package com.stellar.exile.ui.viewmodel
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.stellar.exile.core.GameConfig
import com.stellar.exile.data.repository.GameRepository
import com.stellar.exile.domain.adapter.LocalGameAdapter
import com.stellar.exile.domain.command.*
import com.stellar.exile.domain.model.GameState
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
    
    fun onAddFuelClicked() { adapter.processCommand(AddFuelCommand()); saveGame() }
    fun onBuildModuleClicked() { adapter.processCommand(BuildModuleCommand()); saveGame() }
    fun onStartExpeditionClicked() { adapter.processCommand(StartExpeditionCommand()); saveGame() }
    fun onHireHeroClicked() { adapter.processCommand(HireHeroCommand()); saveGame() }
    fun onResolveCrisisClicked() { adapter.processCommand(ResolveCrisisCommand()); saveGame() }
    fun onCraftFilterClicked() { adapter.processCommand(CraftFilterCommand()); saveGame() }
    fun onRaidClicked() { adapter.processCommand(RaidEnemyCommand()); saveGame() }
    fun onStoryChoiceClicked(choice: Int) { adapter.processCommand(MakeStoryChoiceCommand(choice)); saveGame() }

    private fun startSimulation() {
        tickJob?.cancel()
        tickJob = viewModelScope.launch { 
            while (true) {
                delay(GameConfig.TICK_INTERVAL_MS)
                val c = adapter.state.value
                if (!c.isGameOver) {
                    var newEnergy = c.energy
                    var newScrap = c.resources.scrap + GameConfig.SCRAP_PER_TICK
                    var newInfection = c.resources.infection
                    var expActive = c.isExpeditionActive
                    var expTime = c.expeditionTimeLeft
                    var newOxygen = c.resources.oxygen
                    var newFuel = c.resources.fuel
                    var newArtifacts = c.resources.artifacts
                    var newLog = c.logMessage
                    
                    var crisisActive = c.crisisActive
                    var crisisTimer = c.crisisTimer
                    var crisisType = c.crisisType

                    if (c.isReactorOnline) newEnergy = (c.energy - GameConfig.BASE_ENERGY_CONSUMPTION).coerceAtLeast(0f)

                    if (expActive) {
                        expTime -= 1
                        if (expTime <= 0) {
                            expActive = false
                            val multiplier = if (c.pilotCount > 0) 2f else 1f
                            val roll = Random.nextInt(100)
                            if (roll < 40) { newScrap += 30f * multiplier; newLog = "Экспедиция: обломки." }
                            else if (roll < 70) { newFuel += 3f * multiplier; newLog = "Экспедиция: топливо." }
                            else if (roll < 85) { newArtifacts += 1; newLog = "Найден АРТЕФАКТ древних!" }
                            else { newInfection += 15f; newLog = "Экспедиция: заражение." }
                        }
                    }
                    
                    if (!crisisActive && !c.isGameOver) {
                        if (Random.nextInt(100) < GameConfig.CRISIS_CHANCE) {
                            crisisActive = true
                            crisisTimer = GameConfig.CRISIS_TIMEOUT
                            crisisType = (1..3).random()
                            newLog = "КРИЗИС!"
                        }
                    } else if (crisisActive) {
                        crisisTimer -= 1
                        if (crisisTimer <= 0) {
                            crisisActive = false
                            newLog = "КРИЗИС ПРОВАЛЕН!"
                            when (crisisType) {
                                1 -> newEnergy = 0f
                                2 -> newInfection += 25f
                                3 -> newScrap = (newScrap * 0.5f)
                            }
                        }
                    }

                    // Артефакты дают пассивный бонус к лому
                    newScrap += (newArtifacts * 0.5f)
                    
                    val oxyConsumption = if (newInfection > 50f && c.scientistCount == 0) 0.2f else 0f
                    newOxygen = (newOxygen - oxyConsumption).coerceAtLeast(0f)

                    adapter.updateState(c.copy(
                        energy = newEnergy, 
                        resources = c.resources.copy(scrap = newScrap, infection = newInfection, oxygen = newOxygen, fuel = newFuel, artifacts = newArtifacts),
                        isGameOver = (newEnergy <= 0f && c.isReactorOnline) || newOxygen <= 0f,
                        isExpeditionActive = expActive,
                        expeditionTimeLeft = expTime,
                        logMessage = newLog,
                        crisisActive = crisisActive,
                        crisisTimer = crisisTimer,
                        crisisType = crisisType
                    ))
                }
            } 
        }
    }
    override fun onCleared() { super.onCleared(); saveGame(); tickJob?.cancel() }
}
