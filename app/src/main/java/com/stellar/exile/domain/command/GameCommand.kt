package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

// Базовые команды (Пропущены для краткости, но они идентичны прошлым)
class AddFuelCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel <= 0f) return state
        return state.copy(energy = (state.energy + GameConfig.FUEL_ENERGY_GAIN).coerceAtMost(GameConfig.MAX_ENERGY), resources = state.resources.copy(fuel = state.resources.fuel - 1f), isReactorOnline = true, logMessage = "Реактор получил топливо.")
    }
}

class BuildModuleCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.BUILD_COST) return state
        val buildAmount = if (state.engineerCount > 0) 2 else 1
        val newModules = state.modulesBuilt + buildAmount
        return state.copy(resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.BUILD_COST), modulesBuilt = newModules, isGameWon = newModules >= GameConfig.WIN_CONDITION_MODULES, battlePassXp = state.battlePassXp + 10, achievementPoints = state.achievementPoints + 1, logMessage = "Купол построен!")
    }
}

class StartExpeditionCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.isExpeditionActive || state.resources.oxygen < 10f) return state
        return state.copy(resources = state.resources.copy(oxygen = state.resources.oxygen - 10f), isExpeditionActive = true, expeditionTimeLeft = (GameConfig.EXPEDITION_TIME_MS / 1000).toInt(), totalExpeditions = state.totalExpeditions + 1, logMessage = "Экспедиция вылетела...")
    }
}

// ... Остальные базовые команды (Hire, Raid, Boss, Alliance) ...

// ПАТЧИ 31-50: НОВЫЕ КОМАНДЫ
class UpgradeHQCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.HQ_UPGRADE_COST) return state
        return state.copy(resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.HQ_UPGRADE_COST), hqLevel = state.hqLevel + 1, logMessage = "Штаб улучшен до ур. ${state.hqLevel + 1}!")
    }
}

class CraftGearCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.GEAR_CRAFT_COST) return state
        val roll = (0..2).random()
        return when(roll) {
            0 -> state.copy(resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.GEAR_CRAFT_COST), gearLevel = state.gearLevel + 1, logMessage = "Создана экипировка! +1 Броня.")
            1 -> state.copy(resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.GEAR_CRAFT_COST), weaponLevel = state.weaponLevel + 1, logMessage = "Создано оружие! +1 Урон.")
            else -> state.copy(resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.GEAR_CRAFT_COST), armorLevel = state.armorLevel + 1, logMessage = "Создан щит! +1 Защита.")
        }
    }
}

class TradeMarketCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.MARKET_TRADE_COST) return state
        val price = Random.nextInt(10, 30)
        return state.copy(resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.MARKET_TRADE_COST, gold = state.resources.gold + price), marketTrades = state.marketTrades + 1, logMessage = "Рынок: продано 50 лома за $price золота.")
    }
}

class ActivateShieldCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.SHIELD_COST) return state
        return state.copy(resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.SHIELD_COST, shieldActive = true), logMessage = "Щит активирован на 1 ход. Рейды отбиты!")
    }
}

class SendGiftCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.GIFT_COST) return state
        return state.copy(resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.GIFT_COST, allianceTokens = state.resources.allianceTokens + 5), giftsSent = state.giftsSent + 1, logMessage = "Подарок отправлен союзнику! +5 Токенов.")
    }
}
