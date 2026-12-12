package com.stellar.exile.data.local
import androidx.room.Entity
import androidx.room.PrimaryKey
@Entity(tableName = "game_save")
data class GameEntity(@PrimaryKey val id: Int = 1, val energy: Float, val fuel: Float, val scrap: Float, val oxygen: Float, val isReactorOnline: Boolean, val modulesBuilt: Int)
