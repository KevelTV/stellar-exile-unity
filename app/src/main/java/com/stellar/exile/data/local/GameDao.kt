package com.stellar.exile.data.local
import androidx.room.Dao
import androidx.room.Insert
import androidx.room.OnConflictStrategy
import androidx.room.Query
@Dao interface GameDao {
    @Query("SELECT * FROM game_save WHERE id = 1") suspend fun getGameState(): GameEntity?
    @Insert(onConflict = OnConflictStrategy.REPLACE) suspend fun saveGameState(state: GameEntity)
}
