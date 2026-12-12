package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig

data class Resources(
    val fuel: Float = 5f, val scrap: Float = 50f, val gold: Int = 0,
    val crystals: Int = 0, val artifacts: Int = 0, val factionRep: Int = 0
)

data class Boss(val name: String, val hp: Int, val maxHp: Int, val rewardGold: Int)
data class GearItem(val slot: Int, val level: Int = 1, val rarity: Int = 1)

data class GameState(
    val energy: Float = 100f, val resources: Resources = Resources(), 
    val modulesBuilt: Int = 0, val armyCount: Int = 0,
    val currentBoss: Boss = Boss("Разрушитель", 1000, 1000, 500),
    val dungeonFloor: Int = 1,
    
    val playerLevel: Int = 1, val playerXp: Int = 0,
    val talentEconomy: Int = 0, val talentCombat: Int = 0, val talentScience: Int = 0,
    val battleRating: Int = 10,
    val gear: List<GearItem> = (0..5).map { GearItem(it) },
    
    // Живой мир (Версия 25.0)
    val currentFaction: Int = 0, // 0-2
    val worldEventActive: Boolean = false,
    val worldEventName: String = "",
    val worldEventHp: Int = 5000,
    val worldEventMaxHp: Int = 5000,
    
    val logMessage: String = "Мир ожил. Следите за событиями.",
    val soundEnabled: Boolean = true, val vibrationEnabled: Boolean = true
)
