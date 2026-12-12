package com.stellar.exile.data.local
import androidx.room.Entity
import androidx.room.PrimaryKey

@Entity(tableName = "game_save")
data class GameEntity(
    @PrimaryKey val id: Int = 1, 
    val energy: Float, val fuel: Float, val scrap: Float, val oxygen: Float, val infection: Float, val artifacts: Int,
    val isReactorOnline: Boolean, val modulesBuilt: Int,
    val engineerCount: Int, val scientistCount: Int, val pilotCount: Int,
    val storyChoiceMade: Boolean, val storyEnding: Int, val isGameWon: Boolean
)
