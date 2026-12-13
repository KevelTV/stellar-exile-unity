package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.*
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

// АТАКА (с пересчетом БР)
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
            val newState = state.copy(
                resources = state.resources.copy(fuel = state.resources.fuel - 1f, gold = state.resources.gold + state.currentEnemy.reward, scrap = state.resources.scrap + 50f),
                currentEnemy = Enemy("Враг ${Random.nextInt(100)}", 500 + state.reactorLevel * 100, 100 + state.reactorLevel * 10, "Экзо"),
                logMessage = "Победа!"
            )
            return newState.copy(battleRating = calculatePower(newState))
        }
        return state.copy(resources = state.resources.copy(fuel = state.resources.fuel - 1f), currentEnemy = state.currentEnemy.copy(hp = newHp), logMessage = "Урон: $damage")
    }
}

// УЛУЧШЕНИЕ РЕАКТОРА
class UpgradeReactorCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val cost = GameConfig.REACTOR_UPGRADE_COST_BASE * state.reactorLevel
        if (state.resources.scrap < cost) return state.copy(logMessage = "Нужно $cost Лома!")
        val newState = state.copy(reactorLevel = state.reactorLevel + 1, resources = state.resources.copy(scrap = state.resources.scrap - cost), logMessage = "Реактор улучшен!")
        return newState.copy(battleRating = calculatePower(newState))
    }
}

// ПОДАРОК (Тратит золото, дает популярность)
class SendGiftCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.gold < GameConfig.GIFT_COST) return state.copy(logMessage = "Нужно ${GameConfig.GIFT_COST} Золота!")
        val popGain = Random.nextInt(1, 5)
        return state.copy(
            resources = state.resources.copy(gold = state.resources.gold - GameConfig.GIFT_COST),
            giftsSent = state.giftsSent + 1,
            popularity = state.popularity + popGain,
            logMessage = "Подарок отправлен! +$popGain Популярности."
        )
    }
}

// ЛАЙК (Симуляция ботов)
class RequestLikeCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val likes = Random.nextInt(1, 3)
        val crystalsGained = if (state.popularity + likes >= 10) 20 else 0
        return state.copy(
            popularity = if (crystalsGained > 0) (state.popularity + likes) - 10 else state.popularity + likes,
            resources = state.resources.copy(crystals = state.resources.crystals + crystalsGained),
            logMessage = "Получено $likes лайков! ${if (crystalsGained > 0) "+20 Кристаллов за 10 лайков!" else ""}"
        )
    }
}

// КАЛЕНДАРЬ (Смена дня)
class NextDayCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val nextDay = (state.lastLoginDay + 1) % 7
        return state.copy(
            lastLoginDay = nextDay,
            logMessage = "Новый день: ${GameConfig.CALENDAR_EVENTS[nextDay]}"
        )
    }
}
