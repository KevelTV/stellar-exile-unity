package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.*
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

// 1. ПОПУЛЯРНОСТЬ (Лайки)
class RequestLikeCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val likes = Random.nextInt(1, 5)
        val crystals = if (state.popularity + likes >= 10) 50 else 0
        val newPop = if (crystals > 0) (state.popularity + likes) - 10 else state.popularity + likes
        return state.copy(
            popularity = newPop,
            resources = state.resources.copy(crystals = state.resources.crystals + crystals),
            logMessage = "Получено $likes лайков! ${if (crystals > 0) "+50 Кристаллов за 10 лайков!" else ""}"
        )
    }
}

// 2. ЭКСПЕДИЦИОННАЯ АРЕНА
class FightExpeditionCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.expeditionTickets <= 0) return state.copy(logMessage = "Нет билетов!")
        val win = Random.nextBoolean()
        return if (win) {
            state.copy(
                expeditionTickets = state.expeditionTickets - 1,
                expeditionWins = state.expeditionWins + 1,
                logMessage = "Экспедиция: ПОБЕДА! +1 Победа."
            )
        } else {
            state.copy(expeditionTickets = state.expeditionTickets - 1, logMessage = "Экспедиция: Поражение.")
        }
    }
}

// 3. КАЛЕНДАРЬ (Смена дня)
class AdvanceDayCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val nextDay = (state.currentCalendarDay + 1) % 7
        return state.copy(
            currentCalendarDay = nextDay,
            logMessage = "Наступил новый день: ${GameConfig.CALENDAR_EVENTS[nextDay]}"
        )
    }
}

// 4. МИССИИ СЕТИ
class CompleteMissionCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.missionsCompleted >= 3) return state.copy(logMessage = "Все миссии выполнены!")
        return state.copy(
            missionsCompleted = state.missionsCompleted + 1,
            resources = state.resources.copy(gold = state.resources.gold + 500),
            logMessage = "Миссия выполнена! +500 Золота."
        )
    }
}

// 5. КАРТА MERGEVENTURE (Расчистка тумана)
class ClearFogCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.mergeFogCleared >= 5) return state.copy(logMessage = "Весь туман расчищен!")
        if (state.resources.heroShards < 5) return state.copy(logMessage = "Нужно 5 Осколков для расчистки!")
        return state.copy(
            mergeFogCleared = state.mergeFogCleared + 1,
            resources = state.resources.copy(heroShards = state.resources.heroShards - 5, gold = state.resources.gold + 1000),
            logMessage = "Туман расчищен! Открыта зона: ${GameConfig.MERGE_ZONES[state.mergeFogCleared]}"
        )
    }
}

// СТАРЫЕ КОМАНДЫ (Оставляем для работы)
class UpgradeReactorCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        val cost = GameConfig.REACTOR_UPGRADE_COST_BASE * state.reactorLevel
        if (state.resources.scrap < cost) return state.copy(logMessage = "Нужно $cost Лома!")
        return state.copy(reactorLevel = state.reactorLevel + 1, resources = state.resources.copy(scrap = state.resources.scrap - cost), logMessage = "Реактор улучшен!")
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
                currentEnemy = Enemy("Враг", 500 + state.reactorLevel * 100, 100 + state.reactorLevel * 10, "Экзо-скелеты"),
                logMessage = "Победа!"
            )
        }
        return state.copy(resources = state.resources.copy(fuel = state.resources.fuel - 1f), currentEnemy = state.currentEnemy.copy(hp = newHp))
    }
}

class StartDefenseCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.defenseActive) return state
        return state.copy(defenseActive = true, defenseWave = 1, defenseHp = 100, logMessage = "ОБОРОНА НАЧАЛАСЬ!")
    }
}

class DefendWaveCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (!state.defenseActive) return state
        if (state.defenseWave >= 10) {
            return state.copy(defenseActive = false, resources = state.resources.copy(gold = state.resources.gold + 200), logMessage = "ПОБЕДА В ОБОРОНЕ!")
        }
        return state.copy(defenseWave = state.defenseWave + 1, resources = state.resources.copy(gold = state.resources.gold + 50), logMessage = "Волна отбита!")
    }
}
