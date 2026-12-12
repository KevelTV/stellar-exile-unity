package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.*
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

// Базовые
class AttackEnemyCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel < 1f) return state
        val damage = Random.nextInt(100, 300) + state.reactorLevel * 50
        val newHp = (state.currentEnemy.hp - damage).coerceAtLeast(0)
        if (newHp <= 0) {
            return state.copy(
                resources = state.resources.copy(fuel = state.resources.fuel - 1f, gold = state.resources.gold + state.currentEnemy.reward),
                currentEnemy = Enemy("Враг", 500, 100, "Экзо"),
                logMessage = "Победа!"
            )
        }
        return state.copy(resources = state.resources.copy(fuel = state.resources.fuel - 1f), currentEnemy = state.currentEnemy.copy(hp = newHp))
    }
}

class UpgradeReactorCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val cost = GameConfig.REACTOR_UPGRADE_COST_BASE * state.reactorLevel
        if (state.resources.scrap < cost) return state.copy(logMessage = "Нужно $cost Лома!")
        return state.copy(reactorLevel = state.reactorLevel + 1, resources = state.resources.copy(scrap = state.resources.scrap - cost), logMessage = "Реактор улучшен!")
    }
}

// Биолаборатория
class UpgradeBioCommand(private val index: Int) : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.bioUpgrades[index]) return state
        if (state.resources.gold < GameConfig.BIO_UPGRADE_COST) return state
        val newUpgrades = state.bioUpgrades.toMutableList()
        newUpgrades[index] = true
        return state.copy(resources = state.resources.copy(gold = state.resources.gold - GameConfig.BIO_UPGRADE_COST), bioUpgrades = newUpgrades, logMessage = "Био-улучшение активно!")
    }
}

// Промзона
class CaptureZoneCommand(private val index: Int) : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.capturedZones[index]) return state
        if (state.resources.gold < GameConfig.ZONE_CAPTURE_COST) return state
        val newZones = state.capturedZones.toMutableList()
        newZones[index] = true
        return state.copy(resources = state.resources.copy(gold = state.resources.gold - GameConfig.ZONE_CAPTURE_COST), capturedZones = newZones, logMessage = "Зона захвачена!")
    }
}
