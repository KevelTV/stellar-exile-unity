package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.Boss
import com.stellar.exile.domain.model.GameState
import kotlin.random.Random

interface GameCommand { fun execute(state: GameState): GameState }

class AttackBossCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel < 1f) return state
        
        // Бонус от БР: чем выше БР, тем сильнее урон (динамическая сложность)
        val brBonus = 1f + (state.battleRating / 100f)
        val damage = ((state.armyCount * 10 + Random.nextInt(10, 50)) * brBonus).toInt()
        val newHp = (state.currentBoss.hp - damage).coerceAtLeast(0)
        
        if (newHp <= 0) {
            val newFloor = state.dungeonFloor + 1
            val newBR = state.battleRating + (newFloor * 2)
            
            // Дроп репутации фракции
            val factionDrop = Random.nextInt(5, 20)

            return state.copy(
                resources = state.resources.copy(
                    fuel = state.resources.fuel - 1f, 
                    gold = state.resources.gold + state.currentBoss.rewardGold,
                    factionRep = state.resources.factionRep + factionDrop
                ),
                currentBoss = Boss("Босс $newFloor", 1000 + (newFloor * 800), 1000 + (newFloor * 800), 500 + (newFloor * 200)),
                dungeonFloor = newFloor,
                battleRating = newBR,
                logMessage = "Победа! +$factionDrop репутации."
            )
        }
        return state.copy(resources = state.resources.copy(fuel = state.resources.fuel - 1f), currentBoss = state.currentBoss.copy(hp = newHp), logMessage = "Урон: $damage")
    }
}

// Мировое событие
class AttackWorldEventCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (!state.worldEventActive) return state
        val damage = (state.armyCount * 20 + Random.nextInt(50, 100))
        val newHp = (state.worldEventHp - damage).coerceAtLeast(0)
        
        if (newHp <= 0) {
            return state.copy(
                worldEventActive = false,
                resources = state.resources.copy(crystals = state.resources.crystals + 100, gold = state.resources.gold + 500),
                logMessage = "Мировое событие завершено! +100 Кристаллов."
            )
        }
        return state.copy(worldEventHp = newHp, logMessage = "Урон по событию: $damage")
    }
}

// Смена фракции
class SwitchFactionCommand(private val factionId: Int) : GameCommand {
    override fun execute(state: GameState): GameState {
        return state.copy(currentFaction = factionId, logMessage = "Вы вступили в ${GameConfig.FACTIONS[factionId]}")
    }
}
