package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig

data class Resources(val fuel: Float = 5f, val scrap: Float = 50f, val gold: Int = 0, val crystals: Int = 0, val heroShards: Int = 0)
data class Hero(val id: Int, val name: String, val rarity: Int, val level: Int = 1, val isUnlocked: Boolean = false)
data class Army(val exoskeletons: Int = 10, val strikers: Int = 5, val drones: Int = 5)
data class Enemy(val name: String, val hp: Int, val reward: Int, val type: String)

data class GameState(
    val energy: Float = 100f, val resources: Resources = Resources(), 
    val battleRating: Int = 10,
    val reactorLevel: Int = 1,
    val army: Army = Army(),
    val currentEnemy: Enemy = Enemy("Пиратский фрегат", 500, 100, "Экзо-скелеты"),
    val heroes: List<Hero> = emptyList(),
    val activeHeroId: Int = -1,
    
    // Биолаборатория
    val bioUpgrades: List<Boolean> = List(GameConfig.BIO_UPGRADES.size) { false },
    
    // Промзона
    val capturedZones: List<Boolean> = List(GameConfig.INDUSTRIAL_ZONES.size) { false },
    
    val logMessage: String = "Биолаборатория и Промзона активны.",
    val soundEnabled: Boolean = true, val vibrationEnabled: Boolean = true
)
