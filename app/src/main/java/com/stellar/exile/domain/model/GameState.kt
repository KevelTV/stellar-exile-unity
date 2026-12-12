package com.stellar.exile.domain.model
import com.stellar.exile.core.GameConfig

data class Resources(val fuel: Float = 5f, val scrap: Float = 50f, val gold: Int = 0, val crystals: Int = 0)

data class Hero(
    val id: Int, 
    val name: String, 
    val generation: Int, 
    val level: Int = 1, 
    val skill: String = GameConfig.SKILLS.random(),
    val isUnlocked: Boolean = false
)

data class Army(
    val exoskeletons: Int = 10, 
    val strikers: Int = 5, 
    val drones: Int = 5 
)

data class Enemy(val name: String, val hp: Int, val reward: Int, val type: String)

data class GameState(
    val energy: Float = 100f, val resources: Resources = Resources(), 
    val battleRating: Int = 10, // Это наша "Мощь"
    
    val army: Army = Army(),
    val currentEnemy: Enemy = Enemy("Пиратский фрегат", 500, 100, GameConfig.TROOP_EXO),
    
    val heroes: List<Hero> = emptyList(),
    val activeHeroId: Int = -1,
    
    val logMessage: String = "Система расчета Мощи активна. Прокачивайте всё для роста БР.",
    val soundEnabled: Boolean = true, val vibrationEnabled: Boolean = true
)
