package com.stellar.exile
import android.app.Application
import androidx.room.Room
import com.stellar.exile.data.local.AppDatabase
import com.stellar.exile.data.repository.GameRepository
class StellarApp : Application() {
    lateinit var repository: GameRepository; private set
    override fun onCreate() {
        super.onCreate()
        repository = GameRepository(Room.databaseBuilder(applicationContext, AppDatabase::class.java, "stellar_exile.db").fallbackToDestructiveMigration().build().gameDao())
    }
}
