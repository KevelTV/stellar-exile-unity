package com.stellar.exile.domain.command
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
interface GameCommand { fun execute(state: GameState): GameState }
class AddFuelCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.fuel <= 0f) return state
        return state.copy(
            energy = (state.energy + GameConfig.FUEL_ENERGY_GAIN).coerceAtMost(GameConfig.MAX_ENERGY),
            resources = state.resources.copy(fuel = state.resources.fuel - 1f), 
            isReactorOnline = true
        )
    }
}
class BuildModuleCommand : GameCommand {
    override fun execute(state: GameState): GameState {
        if (state.resources.scrap < GameConfig.BUILD_COST) return state
        return state.copy(
            resources = state.resources.copy(scrap = state.resources.scrap - GameConfig.BUILD_COST),
            modulesBuilt = state.modulesBuilt + 1
        )
    }
}
