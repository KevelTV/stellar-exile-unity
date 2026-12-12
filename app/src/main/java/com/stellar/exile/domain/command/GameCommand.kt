package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.*
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

// Пересчет БР (Только Реактор, так как Лаборатория и Казармы убраны)
fun calculatePower(state: GameState): Int {
    val heroPower = state.heroes.filter { it.isUnlocked }.sumOf { (it.level * 50) + (it.generation * 100) + (it.stars * 200) }
    val armyPower = (state.army.exoskeletons + state.army.strikers + state.army.drones) * 10
    val buildingPower = state.reactorLevel * 50 // Убрали labLevel и barracksLevel
    val advisorPower = state.unlockedAdvisors.size * 100
    return 10 + heroPower + armyPower + buildingPower + advisorPower
}

class UpgradeReactorCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val cost = GameConfig.REACTOR_UPGRADE_COST_BASE * state.reactorLevel
        if (state.resources.scrap < cost) return state.copy(logMessage = "Нужно $cost Лома!")
        val newState = state.copy(reactorLevel = state.reactorLevel + 1, resources = state.resources.copy(scrap = state.resources.scrap - cost))
        return newState.copy(battleRating = calculatePower(newState), logMessage = "Реактор улучшен!")
    }
}

class AttackEnemyCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel < 1f) return state
        val damage = Random.nextInt(100, 300) + state.reactorLevel * 50
        val newHp = (state.currentEnemy.hp - damage).coerceAtLeast(0)
        if (newHp <= 0) {
            return state.copy(
                resources = state.resources.copy(fuel = state.resources.fuel - 1f, gold = state.resources.gold + state.currentEnemy.reward),
                currentEnemy = Enemy("Враг", 500 + state.reactorLevel * 100, 100 + state.reactorLevel * 10, GameConfig.TROOP_EXO),
                logMessage = "Победа!"
            )
        }
        return state.copy(resources = state.resources.copy(fuel = state.resources.fuel - 1f), currentEnemy = state.currentEnemy.copy(hp = newHp))
    }
}

// ОСТАЛЬНЫЕ КОМАНДЫ (ЗАГЛУШКИ ДЛЯ СОБИРАЕМОСТИ)
class AddMergeItemCommand : GameCommand { override fun execute(state: GameState) = state }
class MergeItemsCommand(i1: Int, i2: Int) : GameCommand { override fun execute(state: GameState) = state }
class ScanCommand : GameCommand { override fun execute(state: GameState) = state }
class TapScannerCommand(id: Int) : GameCommand { override fun execute(state: GameState) = state }
class SendSignalCommand : GameCommand { override fun execute(state: GameState) = state }
class UnlockAdvisorCommand(id: Int) : GameCommand { override fun execute(state: GameState) = state }
class FightArenaCommand : GameCommand { override fun execute(state: GameState) = state }
class TrialCommand : GameCommand { override fun execute(state: GameState) = state }
class UnlockZoneCommand : GameCommand { override fun execute(state: GameState) = state }
class SendGiftCommand : GameCommand { override fun execute(state: GameState) = state }
class UpgradeIslandCommand : GameCommand { override fun execute(state: GameState) = state }

// СИМУЛЯЦИЯ РЕЙТИНГА
fun simulateLeaderboard(state: GameState): GameState = state
