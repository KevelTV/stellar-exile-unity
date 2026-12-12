package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig
data class Resources(val fuel: Float = GameConfig.STARTING_FUEL, val scrap: Float = 20f, val oxygen: Float = 100f)
data class GameState(
    val energy: Float = 0f, 
    val resources: Resources = Resources(), 
    val isReactorOnline: Boolean = false, 
    val isGameOver: Boolean = false,
    val modulesBuilt: Int = 0
)
