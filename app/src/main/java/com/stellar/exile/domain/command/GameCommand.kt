package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.*
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

// Функция пересчета БР
fun calculatePower(state: GameState): Int {
    val heroPower = state.heroes.filter { it.isUnlocked }.sumOf { (it.level * 50) + (it.rarity * 100) }
    val armyPower = (state.army.exoskeletons + state.army.strikers + state.army.drones) * 10
    val buildingPower = state.reactorLevel * 50
    return 10 + heroPower + armyPower + buildingPower
}

class AttackEnemyCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel < 1f) return state.copy(logMessage = "Нет топлива!")
        val damage = Random.nextInt(100, 300) + state.reactorLevel * 50
        val newHp = (state.currentEnemy.hp - damage).coerceAtLeast(0)
        
        if (newHp <= 0) {
            // Награда за победу
            val newState = state.copy(
                resources = state.resources.copy(
                    fuel = state.resources.fuel - 1f, 
                    gold = state.resources.gold + state.currentEnemy.reward,
                    scrap = state.resources.scrap + 50f // Бонус лома за победу
                ),
                currentEnemy = Enemy("Враг ${Random.nextInt(100)}", 500 + state.reactorLevel * 100, 100 + state.reactorLevel * 10, "Экзо"),
                logMessage = "Победа! +50 Лома, +${state.currentEnemy.reward} Золота."
            )
            // Пересчитываем БР
            return newState.copy(battleRating = calculatePower(newState))
        }
        return state.copy(resources = state.resources.copy(fuel = state.resources.fuel - 1f), currentEnemy = state.currentEnemy.copy(hp = newHp), logMessage = "Урон: $damage. HP: $newHp")
    }
}

class UpgradeReactorCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val cost = GameConfig.REACTOR_UPGRADE_COST_BASE * state.reactorLevel
        if (state.resources.scrap < cost) return state.copy(logMessage = "Нужно $cost Лома! (У вас ${state.resources.scrap.toInt()})")
        
        val newState = state.copy(
            reactorLevel = state.reactorLevel + 1, 
            resources = state.resources.copy(scrap = state.resources.scrap - cost), 
            logMessage = "Реактор улучшен до ур. ${state.reactorLevel + 1}!"
        )
        // Пересчитываем БР
        return newState.copy(battleRating = calculatePower(newState))
    }
}

class ResetHeroCommand(private val heroId: Int) : GameCommand {
    override fun execute(state: GameState): GameState {
        val hero = state.heroes.find { it.id == heroId } ?: return state
        if (hero.level <= 1) return state.copy(logMessage = "Герой уже 1 уровня!")
        val refundExp = (hero.level - 1) * 100
        val updatedHeroes = state.heroes.map { if (it.id == heroId) it.copy(level = 1) else it }
        return state.copy(heroes = updatedHeroes, resources = state.resources.copy(heroExp = state.resources.heroExp + refundExp), logMessage = "Сброс: возвращено $refundExp опыта.")
    }
}

class AssignToTrainingSlotCommand(private val heroId: Int) : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.reactorLevel < GameConfig.TRAINING_CAMP_UNLOCK_LEVEL) return state.copy(logMessage = "Нужен Реактор ур. ${GameConfig.TRAINING_CAMP_UNLOCK_LEVEL}!")
        val hero = state.heroes.find { it.id == heroId } ?: return state
        if (hero.isInTrainingSlot) return state.copy(logMessage = "Уже в слоте!")
        val instructors = state.heroes.filter { it.isUnlocked && !it.isInTrainingSlot }.sortedByDescending { it.level }.take(5)
        if (instructors.size < 5) return state.copy(logMessage = "Нужно 5 героев-инструкторов!")
        val lowestLvl = instructors.last().level
        val updatedHeroes = state.heroes.map { if (it.id == heroId) it.copy(level = lowestLvl, isInTrainingSlot = true) else it }
        return state.copy(heroes = updatedHeroes, logMessage = "Буст! ${hero.name} -> ур. $lowestLvl.")
    }
}
