package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig

data class Resources(
    val fuel: Float = GameConfig.STARTING_FUEL, 
    val scrap: Float = 50f, 
    val oxygen: Float = 100f,
    val infection: Float = 0f,
    val artifacts: Int = 0 // Новый ресурс
)

data class GameState(
    val energy: Float = 0f, 
    val resources: Resources = Resources(), 
    val isReactorOnline: Boolean = false, 
    val isGameOver: Boolean = false,
    val modulesBuilt: Int = 0,
    val isExpeditionActive: Boolean = false,
    val expeditionTimeLeft: Int = 0,
    val engineerCount: Int = 0,
    val scientistCount: Int = 0,
    val pilotCount: Int = 0,
    val logMessage: String = "Системы инициализированы...",
    val crisisActive: Boolean = false,
    val crisisTimer: Int = 0,
    val crisisType: Int = 0,
    // Сюжет
    val storyChoiceMade: Boolean = false,
    val storyEnding: Int = 0, // 1 - Наука, 2 - Диктатура
    val isGameWon: Boolean = false
)
