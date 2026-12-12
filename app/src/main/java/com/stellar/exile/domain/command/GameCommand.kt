package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.*
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

// Функция пересчета Мощи (БР)
fun calculatePower(state: GameState): Int {
    val heroPower = state.heroes.filter { it.isUnlocked }.sumOf { (it.level * 50) + (it.generation * 100) + (it.stars * 200) }
    val armyPower = (state.army.exoskeletons + state.army.strikers + state.army.drones) * 10
    // Используем reactorLevel вместо modulesBuilt
    val buildingPower = (state.reactorLevel + state.labLevel + state.barracksLevel) * 50 
    return 10 + heroPower + armyPower + buildingPower
}

class AttackEnemyCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel < 1f) return state
        
        var armyDamage = (state.army.exoskeletons * 5) + (state.army.strikers * 10) + (state.army.drones * 8)
        val counterBonus = when {
            state.army.strikers > 0 && state.currentEnemy.type == GameConfig.TROOP_DRONE -> 1.5f
            state.army.drones > 0 && state.currentEnemy.type == GameConfig.TROOP_EXO -> 1.5f
            state.army.exoskeletons > 0 && state.currentEnemy.type == GameConfig.TROOP_STRIKER -> 1.5f
            else -> 1.0f
        }
        armyDamage = (armyDamage * counterBonus).toInt()
        
        val activeHero = state.heroes.find { it.id == state.activeHeroId }
        val heroDamage = activeHero?.let { ((it.level * 20) + (it.generation * 100)) * (1 + it.stars * 0.1f) }?.toInt() ?: 0
        
        val totalDamage = armyDamage + heroDamage + Random.nextInt(10, 30)
        val newHp = (state.currentEnemy.hp - totalDamage).coerceAtLeast(0)
        
        if (newHp <= 0) {
            val newState = state.copy(
                resources = state.resources.copy(fuel = state.resources.fuel - 1f, gold = state.resources.gold + state.currentEnemy.reward),
                currentEnemy = Enemy("Враг ${Random.nextInt(100)}", 500 + state.reactorLevel * 100, 100 + state.reactorLevel * 10, listOf(GameConfig.TROOP_EXO, GameConfig.TROOP_STRIKER, GameConfig.TROOP_DRONE).random()),
                logMessage = "Победа!"
            )
            return newState.copy(battleRating = calculatePower(newState))
        }
        
        val losses = Random.nextInt(1, 4)
        return state.copy(
            resources = state.resources.copy(fuel = state.resources.fuel - 1f),
            currentEnemy = state.currentEnemy.copy(hp = newHp),
            army = state.army.copy(exoskeletons = (state.army.exoskeletons - losses).coerceAtLeast(0)),
            logMessage = "Урон: $totalDamage. Потери: -$losses."
        )
    }
}

class UpgradeReactorCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val cost = GameConfig.REACTOR_UPGRADE_COST_BASE * state.reactorLevel
        if (state.resources.scrap < cost) return state.copy(logMessage = "Нужно $cost Лома!")
        val newState = state.copy(reactorLevel = state.reactorLevel + 1, resources = state.resources.copy(scrap = state.resources.scrap - cost))
        return newState.copy(battleRating = calculatePower(newState), logMessage = "Реактор улучшен!")
    }
}
