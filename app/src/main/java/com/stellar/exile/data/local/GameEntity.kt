package com.stellar.exile.data.local
import androidx.room.Entity
import androidx.room.PrimaryKey

@Entity(tableName = "game_save")
data class GameEntity(
    @PrimaryKey val id: Int = 1,
    val fuel: Float, val scrap: Float, val gold: Int, val crystals: Int, val heroShards: Int,
    val darkMatter: Int, val singularityCores: Int, val blueprints: Int, val heroExp: Int,
    val battleRating: Int, val reactorLevel: Int,
    val exoskeletons: Int, val strikers: Int, val drones: Int,
    val activeHeroId: Int, val heroesJson: String, val commanderGearJson: String
)
