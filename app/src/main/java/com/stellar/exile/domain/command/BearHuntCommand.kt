package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import kotlin.random.Random

class BearHuntAttackCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        // Так как в новой модели нет activeEvent и bossHp, мы делаем заглушку
        // или используем eventScore (если он есть). Если нет - просто даем награду.
        val damage = state.army.exoskeletons * 10 + state.army.strikers * 15 + state.army.drones * 12
        return state.copy(
            resources = state.resources.copy(
                gold = state.resources.gold + damage,
                crystals = state.resources.crystals + (damage / 10)
            ),
            logMessage = "Охота: вы нанесли $damage урона. Получено ${damage/10} Кристаллов."
        )
    }
}
