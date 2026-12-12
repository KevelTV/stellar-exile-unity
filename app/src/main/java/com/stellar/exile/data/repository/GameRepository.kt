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
            resources = Resources(e.fuel, e.scrap, e.oxygen, e.infection, e.artifacts), 
            isReactorOnline = e.isReactorOnline, modulesBuilt = e.modulesBuilt,
            engineerCount = e.engineerCount, scientistCount = e.scientistCount, pilotCount = e.pilotCount,
            storyChoiceMade = e.storyChoiceMade, storyEnding = e.storyEnding, isGameWon = e.isGameWon
        )
    }
    suspend fun saveGame(s: GameState) = dao.saveGameState(
        GameEntity(1, s.energy, s.resources.fuel, s.resources.scrap, s.resources.oxygen, s.resources.infection, s.resources.artifacts,
            s.isReactorOnline, s.modulesBuilt, s.engineerCount, s.scientistCount, s.pilotCount,
            s.storyChoiceMade, s.storyEnding, s.isGameWon)
    )
}
