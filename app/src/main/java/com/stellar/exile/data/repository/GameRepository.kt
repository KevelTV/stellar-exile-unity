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
        val heroType = object : TypeToken<List<Hero>>() {}.type
        val heroes: List<Hero> = try { gson.fromJson(e.heroesJson, heroType) ?: emptyList() } catch (ex: Exception) { emptyList() }
        
        val bioType = object : TypeToken<List<Boolean>>() {}.type
        val bioUpgrades: List<Boolean> = try { gson.fromJson(e.bioUpgradesJson, bioType) ?: List(3){false} } catch (ex: Exception) { List(3){false} }
        
        val zoneType = object : TypeToken<List<Boolean>>() {}.type
        val zones: List<Boolean> = try { gson.fromJson(e.capturedZonesJson, zoneType) ?: List(3){false} } catch (ex: Exception) { List(3){false} }

        return GameState(
            resources = Resources(e.fuel, e.scrap, e.gold, e.crystals, e.heroShards),
            battleRating = e.battleRating, reactorLevel = e.reactorLevel,
            army = Army(e.exoskeletons, e.strikers, e.drones),
            activeHeroId = e.activeHeroId, heroes = heroes,
            bioUpgrades = bioUpgrades, capturedZones = zones
        )
    }

    suspend fun saveGame(s: GameState) = dao.saveGameState(
        GameEntity(
            id = 1,
            fuel = s.resources.fuel, scrap = s.resources.scrap, gold = s.resources.gold, crystals = s.resources.crystals, heroShards = s.resources.heroShards,
            battleRating = s.battleRating, reactorLevel = s.reactorLevel,
            exoskeletons = s.army.exoskeletons, strikers = s.army.strikers, drones = s.army.drones,
            activeHeroId = s.activeHeroId, heroesJson = gson.toJson(s.heroes),
            bioUpgradesJson = gson.toJson(s.bioUpgrades), capturedZonesJson = gson.toJson(s.capturedZones)
        )
    )
}
