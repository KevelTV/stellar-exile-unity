package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig

data class Resources(
    val fuel: Float = 100f, val scrap: Float = 500f, val gold: Int = 1000, 
    val crystals: Int = 100, val heroShards: Int = 0, val darkMatter: Int = 0,
    val singularityCores: Int = 0, val blueprints: Int = 0, val heroExp: Int = 0
)

data class Hero(
    val id: Int, val name: String, val generation: Int, val rarity: Int, val level: Int = 1, 
    val isUnlocked: Boolean = false, val gearLevels: List<Int> = List(6) { 0 }, val gearMastery: List<Int> = List(6) { 0 },
    val isInTrainingSlot: Boolean = false
) {
    fun getGearAttackBonus(): Int = ((gearLevels[0] + gearLevels[3] + gearLevels[4]) * 10 * (1f + gearMastery.sum() * 0.1f)).toInt()
}

data class CommanderGear(
    val helmetRank: Int = 0, val helmetStars: Int = 1, val chestRank: Int = 0, val chestStars: Int = 1,
    val glovesRank: Int = 0, val glovesStars: Int = 1, val bootsRank: Int = 0, val bootsStars: Int = 1,
    val weaponRank: Int = 0, val weaponStars: Int = 1, val accessoryRank: Int = 0, val accessoryStars: Int = 1
)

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
    val commanderGear: CommanderGear = CommanderGear(),
    
    // Социальные системы
    val popularity: Int = 0,
    val giftsSent: Int = 0,
    val lastLoginDay: Int = 0, // Для календаря (0-6)
    
    val logMessage: String = "Социальные системы активны.",
    val soundEnabled: Boolean = true, val vibrationEnabled: Boolean = true
)
