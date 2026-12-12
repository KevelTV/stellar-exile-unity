package com.stellar.exile.domain.command

import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import kotlin.random.Random

class BearHuntAttackCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.activeEvent != GameConfig.EVENT_BEAR_HUNT) return state
        
        // Игрок и боты наносят урон
        val playerDamage = state.army.exoskeletons * 10 + state.army.strikers * 15 + state.army.drones * 12
        val botDamage = Random.nextInt(500, 2000)
        val totalDamage = playerDamage + botDamage
        
        val newHp = (state.bossHp - totalDamage).coerceAtLeast(0)
        val newScore = state.eventScore + playerDamage // Учитываем только урон игрока для награды

        if (newHp <= 0) {
            // Босс мертв - рассчитываем награду по урону (eventScore)
            val (crystals, shards) = when {
                newScore >= 50000 -> 500 to 20
                newScore >= 20000 -> 200 to 10
                newScore >= 5000 -> 50 to 5
                else -> 10 to 1
            }
            
            return state.copy(
                activeEvent = 0, 
                bossHp = 10000, 
                eventScore = 0, // Сброс для следующего ивента
                resources = state.resources.copy(
                    crystals = state.resources.crystals + crystals,
                    heroShards = state.resources.heroShards + shards
                ),
                logMessage = "Охота завершена! Ваш урон: $newScore. Награда: +$crystals Кристаллов, +$shards Осколков."
            )
        }
        
        return state.copy(
            bossHp = newHp, 
            eventScore = newScore,
            logMessage = "Ваш урон: $playerDamage. Урон союзников: $botDamage. Всего нанесено: $totalDamage."
        )
    }
}
