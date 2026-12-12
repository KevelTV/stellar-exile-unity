package com.stellar.exile.core
object GameConfig {
    const val TICK_INTERVAL_MS = 1000L
    
    val TROOP_EXO = "Экзо-скелеты" 
    val TROOP_STRIKER = "Штурмовики" 
    val TROOP_DRONE = "Дроны-снайперы" 
    
    val HERO_GEN_1 = listOf("Капитан Вэнс", "Инженер Рэй", "Пилот Кира", "Медик Оракул")
    val HERO_GEN_2 = listOf("Снайпер Векс", "Танк Брол", "Хакер Ноль")
    val HERO_GEN_3 = listOf("Кибер-самурай Акира", "Призрак Пустоты", "Титан-Разрушитель")
    // ... (остальные поколения 4-11 можно добавить сюда же)
    
    val SKILLS = listOf("Урон +10%", "Защита +15%", "Добыча +5%", "Крит +5%")
    
    // Веса для расчета Мощи (БР)
    const val WEIGHT_HERO_LEVEL = 50
    const val WEIGHT_HERO_GEN = 100
    const val WEIGHT_TROOP = 10
}
