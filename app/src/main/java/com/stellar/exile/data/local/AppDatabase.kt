package com.stellar.exile.data.local
import androidx.room.Database
import androidx.room.RoomDatabase
@Database(entities = [GameEntity::class], version = 17, exportSchema = false)
abstract class AppDatabase : RoomDatabase() { abstract fun gameDao(): GameDao }
