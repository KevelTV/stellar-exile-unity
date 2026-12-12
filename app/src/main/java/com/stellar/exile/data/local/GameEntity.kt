package com.stellar.exile.data.local
import androidx.room.Entity
import androidx.room.PrimaryKey

@Entity(tableName = "game_save")
data class GameEntity(
    @PrimaryKey val id: Int = 1, 
    val energy: Float, val fuel: Float, val scrap: Float, val oxygen: Float, val infection: Float, val artifacts: Int, val allianceTokens: Int, val gold: Int, val prestige: Int, val shieldActive: Boolean,
    val isReactorOnline: Boolean, val modulesBuilt: Int,
    val engineerCount: Int, val scientistCount: Int, val pilotCount: Int, val droneLevel: Int, val armyCount: Int, val turretCount: Int,
    val hqLevel: Int, val barracksLevel: Int, val labLevel: Int, val factoryLevel: Int, val warehouseLevel: Int,
    val techScrapMultiplier: Int, val techEnergyEfficiency: Int,
    val gearLevel: Int, val armorLevel: Int, val weaponLevel: Int,
    val dailyRewardAvailable: Boolean,
    val isInAlliance: Boolean, val bossHp: Int, val battlePassLevel: Int, val battlePassXp: Int,
    val pvpRating: Int, val pvpWins: Int, val achievementPoints: Int,
    val marketTrades: Int, val giftsSent: Int, val totalClicks: Int, val totalExpeditions: Int, val totalCrisesSolved: Int
)
