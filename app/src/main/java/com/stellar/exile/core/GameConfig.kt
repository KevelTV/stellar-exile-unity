package com.stellar.exile.core
object GameConfig {
    const val MAX_ENERGY = 100f
    const val TICK_INTERVAL_MS = 1000L
    const val BUILD_COST = 10f
    const val XP_PER_LEVEL = 100
    const val TALENT_COST = 50
    
    // Экипировка
    const val GEAR_CRAFT_COST = 100f
    val RARITY_NAMES = listOf("Обычный", "Необычный", "Редкий", "Эпический", "Легендарный")
    val GEAR_NAMES = listOf("Шлем", "Броня", "Оружие", "Перчатки", "Ботинки", "Аксессуар")
    
    // Живой мир
    val FACTIONS = listOf("Пираты Пустоты", "Синдикат Теней", "Железный Легион")
    val WORLD_EVENTS = listOf("Вторжение Роя", "Метеоритный Шторм", "Аномалия Пустоты")
}
