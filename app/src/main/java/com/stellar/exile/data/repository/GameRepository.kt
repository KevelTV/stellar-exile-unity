package com.stellar.exile.data.repository
import com.stellar.exile.data.local.GameDao
import com.stellar.exile.data.local.GameEntity
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.domain.model.Resources

class GameRepository(private val dao: GameDao) {
    suspend fun loadGame(): GameState? {
        val e = dao.getGameState() ?: return null
        return GameState(
            energy = e.energy, 
            resources = Resources(e.fuel, e.scrap, e.oxygen, e.infection, e.artifacts, e.allianceTokens, e.gold, e.prestige, e.shieldActive), 
            isReactorOnline = e.isReactorOnline, modulesBuilt = e.modulesBuilt,
            engineerCount = e.engineerCount, scientistCount = e.scientistCount, pilotCount = e.pilotCount, droneLevel = e.droneLevel, armyCount = e.armyCount, turretCount = e.turretCount,
            hqLevel = e.hqLevel, barracksLevel = e.barracksLevel, labLevel = e.labLevel, factoryLevel = e.factoryLevel, warehouseLevel = e.warehouseLevel,
            techScrapMultiplier = e.techScrapMultiplier, techEnergyEfficiency = e.techEnergyEfficiency,
            gearLevel = e.gearLevel, armorLevel = e.armorLevel, weaponLevel = e.weaponLevel,
            dailyRewardAvailable = e.dailyRewardAvailable,
            isInAlliance = e.isInAlliance, bossHp = e.bossHp, battlePassLevel = e.battlePassLevel, battlePassXp = e.battlePassXp,
            pvpRating = e.pvpRating, pvpWins = e.pvpWins, achievementPoints = e.achievementPoints,
            marketTrades = e.marketTrades, giftsSent = e.giftsSent, totalClicks = e.totalClicks, totalExpeditions = e.totalExpeditions, totalCrisesSolved = e.totalCrisesSolved
        )
    }
    suspend fun saveGame(s: GameState) = dao.saveGameState(
        GameEntity(1, s.energy, s.resources.fuel, s.resources.scrap, s.resources.oxygen, s.resources.infection, s.resources.artifacts, s.resources.allianceTokens, s.resources.gold, s.resources.prestige, s.resources.shieldActive,
            s.isReactorOnline, s.modulesBuilt, s.engineerCount, s.scientistCount, s.pilotCount, s.droneLevel, s.armyCount, s.turretCount,
            s.hqLevel, s.barracksLevel, s.labLevel, s.factoryLevel, s.warehouseLevel, s.techScrapMultiplier, s.techEnergyEfficiency,
            s.gearLevel, s.armorLevel, s.weaponLevel, s.dailyRewardAvailable,
            s.isInAlliance, s.bossHp, s.battlePassLevel, s.battlePassXp, s.pvpRating, s.pvpWins, s.achievementPoints,
            s.marketTrades, s.giftsSent, s.totalClicks, s.totalExpeditions, s.totalCrisesSolved)
    )
}
