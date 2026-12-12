package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig

data class Resources(
    val fuel: Float = GameConfig.STARTING_FUEL, val scrap: Float = 50f, val oxygen: Float = 100f,
    val infection: Float = 0f, val artifacts: Int = 0, val allianceTokens: Int = 0,
    val gold: Int = 0, val prestige: Int = 0, val shieldActive: Boolean = false
)

data class GameState(
    val energy: Float = 0f, val resources: Resources = Resources(), 
    val isReactorOnline: Boolean = false, val isGameOver: Boolean = false,
    val modulesBuilt: Int = 0, val isExpeditionActive: Boolean = false, val expeditionTimeLeft: Int = 0,
    
    // Герои и Армия
    val engineerCount: Int = 0, val scientistCount: Int = 0, val pilotCount: Int = 0,
    val droneLevel: Int = 0, val armyCount: Int = 0, val turretCount: Int = 0,
    
    // Постройки (Патчи 1-5)
    val hqLevel: Int = 1, val barracksLevel: Int = 1, val labLevel: Int = 1,
    val factoryLevel: Int = 1, val warehouseLevel: Int = 1,
    
    // Технологии и Снаряжение (Патчи 6-10)
    val techScrapMultiplier: Int = 1, val techEnergyEfficiency: Int = 1,
    val gearLevel: Int = 0, val armorLevel: Int = 0, val weaponLevel: Int = 0,
    
    // Сюжет и События
    val logMessage: String = "Системы инициализированы...",
    val crisisActive: Boolean = false, val crisisTimer: Int = 0, val crisisType: Int = 0,
    val eventActive: Int = 0, val eventTimer: Int = 0,
    val storyChoiceMade: Boolean = false, val storyEnding: Int = 0, val isGameWon: Boolean = false,
    
    // Мета и Социалка
    val dailyRewardAvailable: Boolean = true, val clickFloatingText: String? = null,
    val soundEnabled: Boolean = true, val vibrationEnabled: Boolean = true,
    val isInAlliance: Boolean = false, val bossHp: Int = GameConfig.BOSS_MAX_HP,
    val battlePassLevel: Int = 1, val battlePassXp: Int = 0,
    val pvpRating: Int = 1000, val pvpWins: Int = 0, val achievementPoints: Int = 0,
    
    // Патчи 31-50
    val marketTrades: Int = 0, val giftsSent: Int = 0, val totalClicks: Int = 0,
    val totalExpeditions: Int = 0, val totalCrisesSolved: Int = 0
)
