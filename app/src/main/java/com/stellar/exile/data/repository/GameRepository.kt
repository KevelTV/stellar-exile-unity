package com.stellar.exile.data.repository
import com.google.gson.Gson
import com.google.gson.reflect.TypeToken
import com.stellar.exile.data.local.GameDao
import com.stellar.exile.data.local.GameEntity
import com.stellar.exile.domain.model.*

class GameRepository(private val dao: GameDao) {
    private val gson = Gson()

    suspend fun loadGame(): GameState? {
        val e = dao.getGameState() ?: return null
        val type = object : TypeToken<List<Hero>>() {}.type
        val heroes: List<Hero> = try { gson.fromJson(e.heroesJson, type) ?: emptyList() } catch (ex: Exception) { emptyList() }

        return GameState(
            resources = Resources(e.fuel, e.scrap, e.gold, e.crystals, e.heroShards),
            battleRating = e.battleRating,
            reactorLevel = e.reactorLevel, labLevel = e.labLevel, barracksLevel = e.barracksLevel,
            army = Army(e.exoskeletons, e.strikers, e.drones),
            activeHeroId = e.activeHeroId,
            heroes = heroes
        )
    }

    suspend fun saveGame(s: GameState) = dao.saveGameState(
        GameEntity(
            id = 1,
            fuel = s.resources.fuel, scrap = s.resources.scrap, gold = s.resources.gold, crystals = s.resources.crystals, heroShards = s.resources.heroShards,
            battleRating = s.battleRating,
            reactorLevel = s.reactorLevel, labLevel = s.labLevel, barracksLevel = s.barracksLevel,
            exoskeletons = s.army.exoskeletons, strikers = s.army.strikers, drones = s.army.drones,
            activeHeroId = s.activeHeroId,
            heroesJson = gson.toJson(s.heroes)
        )
    )
}
