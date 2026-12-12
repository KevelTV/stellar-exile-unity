package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig

data class Resources(val fuel: Float = 5f, val scrap: Float = 50f, val gold: Int = 0, val crystals: Int = 0, val heroShards: Int = 0)

data class Hero(val id: Int, val name: String, val generation: Int, val level: Int = 1, val stars: Int = 1, val isUnlocked: Boolean = false)
data class Army(val exoskeletons: Int = 10, val strikers: Int = 5, val drones: Int = 5)
data class Enemy(val name: String, val hp: Int, val reward: Int, val type: String)

data class GameState(
    val energy: Float = 100f, val resources: Resources = Resources(), 
    val battleRating: Int = 10,
    val reactorLevel: Int = 1,
    val army: Army = Army(),
    val currentEnemy: Enemy = Enemy("Пиратский фрегат", 500, 100, "Экзо-скелеты"),
    val heroes: List<Hero> = emptyList(),
    val activeHeroId: Int = -1,
    
    // Оборона и карта (из прошлой версии)
    val unlockedSectors: Int = 1,
    val defenseActive: Boolean = false,
    val defenseWave: Int = 0,
    val defenseHp: Int = 100,
    
    // НОВЫЕ СИСТЕМЫ
    // 1. Подарки и Популярность
    val popularity: Int = 0,
    val giftsSent: Int = 0,
    
    // 2. Экспедиционная Арена
    val expeditionTickets: Int = 5,
    val expeditionWins: Int = 0,
    val seasonDaysLeft: Int = 7,
    
    // 3. Календарь
    val currentCalendarDay: Int = 0, // 0-6 (Пн-Вс)
    
    // 4. Миссии Сети
    val missionsCompleted: Int = 0,
    
    // 5. Карта Mergeventure
    val mergeFogCleared: Int = 0, // Сколько зон расчищено (0..5)
    
    val logMessage: String = "Финальный рубеж. Все системы активны.",
    val soundEnabled: Boolean = true, val vibrationEnabled: Boolean = true
)
