package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import kotlin.random.Random

class AttackBearCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.activeEvent != GameConfig.EVENT_BEAR_HUNT) return state
        val damage = Random.nextInt(1000, 5000)
        return state.copy(eventScore = state.eventScore + damage, logMessage = "Урон по Левиафану: $damage")
    }
}

class SpinWheelCommand(private val heroId: Int) : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.crystals < 50) return state
        return state.copy(resources = state.resources.copy(crystals = state.resources.crystals - 50, heroShards = state.resources.heroShards + 5), logMessage = "Колесо: +5 Осколков.")
    }
}
