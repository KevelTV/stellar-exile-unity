package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

class AddFuelCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel <= 0f) return state
        return state.copy(
            energy = (state.energy + GameConfig.FUEL_ENERGY_GAIN).coerceAtMost(GameConfig.MAX_ENERGY),
            resources = state.resources.copy(fuel = state.resources.fuel - 1f), 
            isReactorOnline = true,
            logMessage = "Реактор получил топливо."
        )
    }
}

class BuildModuleCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.BUILD_COST) return state
        val buildAmount = if (state.engineerCount > 0) 2 else 1
        val newModules = state.modulesBuilt + buildAmount
        return state.copy(
            resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.BUILD_COST),
            modulesBuilt = newModules,
            isGameWon = newModules >= GameConfig.WIN_CONDITION_MODULES,
            logMessage = if (newModules >= GameConfig.WIN_CONDITION_MODULES) "Колония построена! Финал близок." else "Купол построен! (+$buildAmount)"
        )
    }
}

class StartExpeditionCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.isExpeditionActive || state.resources.oxygen < 10f) return state
        return state.copy(
            resources = state.resources.copy(oxygen = state.resources.oxygen - 10f),
            isExpeditionActive = true,
            expeditionTimeLeft = (GameConfig.EXPEDITION_TIME_MS / 1000).toInt(),
            logMessage = "Экспедиция вылетела..."
        )
    }
}

class HireHeroCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.HIRE_COST) return state
        val newScrap = state.resources.scrap - GameConfig.HIRE_COST
        val roll = (0..2).random()
        var newEngineer = state.engineerCount
        var newScientist = state.scientistCount
        var newPilot = state.pilotCount
        var log = ""
        when (roll) {
            0 -> { newEngineer++; log = "Нанят Инженер!" }
            1 -> { newScientist++; log = "Нанят Учёный!" }
            2 -> { newPilot++; log = "Нанят Пилот!" }
        }
        return state.copy(resources = state.resources.copy(scrap = newScrap), engineerCount = newEngineer, scientistCount = newScientist, pilotCount = newPilot, logMessage = log)
    }
}

class ResolveCrisisCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (!state.crisisActive) return state
        val costScrap = if (state.crisisType == 3) 30f else 10f
        val costEnergy = if (state.crisisType == 1) 20f else 0f
        
        if (state.resources.scrap < costScrap || state.energy < costEnergy) {
            return state.copy(logMessage = "Не хватает ресурсов для решения!")
        }
        return state.copy(
            resources = state.resources.copy(scrap = state.resources.scrap - costScrap),
            energy = state.energy - costEnergy,
            crisisActive = false, crisisTimer = 0,
            logMessage = "Кризис решен!"
        )
    }
}

class CraftFilterCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.CRAFT_COST) return state
        return state.copy(
            resources = state.resources.copy(
                scrap = state.resources.scrap - GameConfig.CRAFT_COST,
                infection = (state.resources.infection - 20f).coerceAtLeast(0f)
            ),
            logMessage = "Фильтры созданы. Заражение снижено на 20%."
        )
    }
}

class RaidEnemyCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.RAID_COST) return state
        // Симуляция PvP: 70% успех
        val success = Random.nextInt(100) < 70
        return if (success) {
            state.copy(
                resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.RAID_COST + 60f, fuel = state.resources.fuel + 2f),
                logMessage = "Рейд успешен! Захвачено 60 лома и 2 топлива."
            )
        } else {
            state.copy(
                resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.RAID_COST),
                logMessage = "Рейд провален. Потеряно 30 лома."
            )
        }
    }
}

class MakeStoryChoiceCommand(private val choice: Int) : GameCommand {
    override fun execute(state: GameState): GameState {
        if (!state.isGameWon || state.storyChoiceMade) return state
        return if (choice == 1) {
            state.copy(
                storyChoiceMade = true, storyEnding = 1,
                resources = state.resources.copy(infection = 0f, oxygen = 100f),
                logMessage = "Выбран путь Науки. Заражение вылечено. Колония спасена."
            )
        } else {
            state.copy(
                storyChoiceMade = true, storyEnding = 2,
                energy = GameConfig.MAX_ENERGY, resources = state.resources.copy(infection = 50f),
                logMessage = "Выбран путь Диктатуры. Энергия восстановлена, но люди напуганы."
            )
        }
    }
}
