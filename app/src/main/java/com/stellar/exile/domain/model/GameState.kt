package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig

data class Resources(
    val fuel: Float = 5f, val scrap: Float = 50f, val gold: Int = 0, val crystals: Int = 0, 
    val heroShards: Int = 0, val artifacts: Int = 0, val mergeTokens: Int = 0, val gifts: Int = 0
)

data class Hero(val id: Int, val name: String, val generation: Int, val level: Int = 1, val stars: Int = 1, val isUnlocked: Boolean = false)
data class Army(val exoskeletons: Int = 10, val strikers: Int = 5, val drones: Int = 5)
data class Enemy(val name: String, val hp: Int, val reward: Int, val type: String)
data class MergeItem(val id: Int, val level: Int)

data class GameState(
    val energy: Float = 100f, val resources: Resources = Resources(), 
    val battleRating: Int = 10,
    val reactorLevel: Int = 1,
    val army: Army = Army(),
    val currentEnemy: Enemy = Enemy("Пиратский фрегат", 500, 100, "Экзо-скелеты"),
    val heroes: List<Hero> = emptyList(),
    val activeHeroId: Int = -1,
    
    // Арена (PvP без потерь)
    val arenaTickets: Int = 5,
    val arenaWins: Int = 0,
    
    // Испытания (Бесконечный урон)
    val trialAttempts: Int = 3,
    val maxTrialDamage: Int = 0,
    
    // Карта Синтеза (Merge Map)
    val mergeGrid: List<MergeItem?> = List(16) { null },
    val unlockedZones: Int = 0, // 0 - все закрыто, до 5
    
    // Социалка (Подарки)
    val giftPoints: Int = 0,
    val popularity: Int = 0,
    
    // Остров (Косметика)
    val islandLevel: Int = 1, // Влияет на цвет фона
    
    // Календарь
    val calendarEvent: String = "Сегодня: Охота",
    
    // Советники
    val unlockedAdvisors: List<Int> = emptyList(),
    
    val logMessage: String = "Экосистема 42.0 активирована.",
    val soundEnabled: Boolean = true, val vibrationEnabled: Boolean = true
)
