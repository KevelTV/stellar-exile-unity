package com.stellar.exile.data.repository
import com.stellar.exile.data.local.GameDao
import com.stellar.exile.data.local.GameEntity
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.domain.model.Resources
class GameRepository(private val dao: GameDao) {
    suspend fun loadGame(): GameState? {
        val e = dao.getGameState() ?: return null
        return GameState(e.energy, Resources(e.fuel, e.scrap, e.oxygen), e.isReactorOnline, false, e.modulesBuilt)
    }
    suspend fun saveGame(s: GameState) = dao.saveGameState(GameEntity(1, s.energy, s.resources.fuel, s.resources.scrap, s.resources.oxygen, s.isReactorOnline, s.modulesBuilt))
}
