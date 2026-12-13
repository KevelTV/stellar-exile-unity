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
        
        val gearType = object : TypeToken<CommanderGear>() {}.type
        val gear: CommanderGear = try { gson.fromJson(e.commanderGearJson, gearType) ?: CommanderGear() } catch (ex: Exception) { CommanderGear() }

        return GameState(
            resources = Resources(e.fuel, e.scrap, e.gold, e.crystals, e.heroShards, e.darkMatter, e.singularityCores, e.blueprints, e.heroExp),
            battleRating = e.battleRating, reactorLevel = e.reactorLevel,
            army = Army(e.exoskeletons, e.strikers, e.drones),
            activeHeroId = e.activeHeroId, heroes = heroes, commanderGear = gear
        )
    }

    suspend fun saveGame(s: GameState) = dao.saveGameState(
        GameEntity(
            id = 1,
            fuel = s.resources.fuel, scrap = s.resources.scrap, gold = s.resources.gold, 
            crystals = s.resources.crystals, heroShards = s.resources.heroShards,
            darkMatter = s.resources.darkMatter, singularityCores = s.resources.singularityCores,
            blueprints = s.resources.blueprints, heroExp = s.resources.heroExp,
            battleRating = s.battleRating, reactorLevel = s.reactorLevel,
            exoskeletons = s.army.exoskeletons, strikers = s.army.strikers, drones = s.army.drones,
            activeHeroId = s.activeHeroId, heroesJson = gson.toJson(s.heroes), commanderGearJson = gson.toJson(s.commanderGear)
        )
    )
}
