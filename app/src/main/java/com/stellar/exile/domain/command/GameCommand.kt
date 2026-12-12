package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.*
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

// Вспомогательная функция для пересчета Мощи (БР)
fun calculatePower(state: GameState): Int {
    // 1. Сила героев (уровень + поколение)
    val heroPower = state.heroes.filter { it.isUnlocked }.sumOf { 
        (it.level * GameConfig.WEIGHT_HERO_LEVEL) + (it.generation * GameConfig.WEIGHT_HERO_GEN) 
    }
    
    // 2. Сила армии (количество войск)
    val armyPower = (state.army.exoskeletons + state.army.strikers + state.army.drones) * GameConfig.WEIGHT_TROOP
    
    // 3. Сила построек (например, модули * 20)
    val basePower = state.modulesBuilt * 20 // Предполагаем, что modulesBuilt есть в GameState (если нет - добавьте)
    
    return 10 + heroPower + armyPower + basePower // 10 - базовое значение
}

class AttackEnemyCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel < 1f) return state
        
        var armyDamage = (state.army.exoskeletons * 5) + (state.army.strikers * 10) + (state.army.drones * 8)
        
        val enemyType = state.currentEnemy.type
        val counterBonus = when {
            state.army.strikers > 0 && enemyType == GameConfig.TROOP_DRONE -> 1.5f
            state.army.drones > 0 && enemyType == GameConfig.TROOP_EXO -> 1.5f
            state.army.exoskeletons > 0 && enemyType == GameConfig.TROOP_STRIKER -> 1.5f
            else -> 1.0f
        }
        armyDamage = (armyDamage * counterBonus).toInt()
        
        val activeHero = state.heroes.find { it.id == state.activeHeroId }
        val heroDamage = activeHero?.let { it.level * 20 + it.generation * 100 } ?: 0
        
        val totalDamage = armyDamage + heroDamage + Random.nextInt(10, 30)
        val newHp = (state.currentEnemy.hp - totalDamage).coerceAtLeast(0)
        
        if (newHp <= 0) {
            val types = listOf(GameConfig.TROOP_EXO, GameConfig.TROOP_STRIKER, GameConfig.TROOP_DRONE)
            val newType = types.random()
            // HP врага теперь зависит от нашей Мощи (БР), чтобы был вызов
            val newEnemyHp = 500 + (state.battleRating * 50) 
            val newEnemy = Enemy("Враг ${Random.nextInt(100)}", newEnemyHp, 100 + state.battleRating, newType)
            
            // ВАЖНО: БР больше не прибавляется вручную, а пересчитывается
            val newState = state.copy(
                resources = state.resources.copy(fuel = state.resources.fuel - 1f, gold = state.resources.gold + state.currentEnemy.reward),
                currentEnemy = newEnemy,
                logMessage = "Победа! (Бонус: x$counterBonus)."
            )
            val newPower = calculatePower(newState)
            return newState.copy(battleRating = newPower, logMessage = newState.logMessage + " Новый БР: $newPower")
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

// При найме войск или героев БР тоже пересчитывается
class RecruitTroopsCommand(private val type: Int) : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.gold < 50) return state.copy(logMessage = "Нужно 50 Золота!")
        val newArmy = when(type) {
            1 -> state.army.copy(exoskeletons = state.army.exoskeletons + 5)
            2 -> state.army.copy(strikers = state.army.strikers + 5)
            else -> state.army.copy(drones = state.army.drones + 5)
        }
        val newState = state.copy(resources = state.resources.copy(gold = state.resources.gold - 50), army = newArmy)
        return newState.copy(battleRating = calculatePower(newState), logMessage = "Нанято 5 бойцов! Мощь выросла.")
    }
}

class SummonHeroCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.crystals < 100) return state.copy(logMessage = "Нужно 100 Кристаллов!")
        
        val br = state.battleRating
        val gen = when {
            br >= 1000 && Random.nextInt(100) < 5 -> 11
            br >= 800 && Random.nextInt(100) < 10 -> 10
            br >= 600 && Random.nextInt(100) < 15 -> 9
            br >= 500 && Random.nextInt(100) < 20 -> 8
            br >= 400 && Random.nextInt(100) < 25 -> 7
            br >= 300 && Random.nextInt(100) < 30 -> 6
            br >= 200 && Random.nextInt(100) < 40 -> 5
            br >= 150 && Random.nextInt(100) < 50 -> 4
            br >= 100 && Random.nextInt(100) < 60 -> 3
            br >= 50 && Random.nextInt(100) < 70 -> 2
            else -> 1
        }
        
        val name = when(gen) {
            1 -> GameConfig.HERO_GEN_1.random()
            2 -> GameConfig.HERO_GEN_2.random()
            3 -> GameConfig.HERO_GEN_3.random()
            // ... (для 4-11 поколений можно использовать заглушки или списки)
            else -> "Легендарный Герой $gen"
        }
        
        val newHero = Hero(Random.nextInt(100000), name, gen, isUnlocked = true)
        val newState = state.copy(
            resources = state.resources.copy(crystals = state.resources.crystals - 100),
            heroes = state.heroes + newHero
        )
        return newState.copy(battleRating = calculatePower(newState), logMessage = "ПРИЗВАН ГЕРОЙ $gen-ГО ПОКОЛЕНИЯ: $name!")
    }
}

class SetActiveHeroCommand(private val id: Int) : GameCommand {
    override fun execute(state: GameState): GameState = state.copy(activeHeroId = id)
}
