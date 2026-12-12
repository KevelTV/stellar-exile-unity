package com.stellar.exile.core
object GameConfig {
    const val TICK_INTERVAL_MS = 1000L
    const val REACTOR_UPGRADE_COST_BASE = 500 // <--- ДОБАВЛЕНО СЮДА
    
    const val EVENT_NONE = 0
    const val EVENT_BEAR_HUNT = 1
    const val EVENT_LUCKY_WHEEL = 2
    const val EVENT_ASTEROID_DEFENSE = 3
    const val EVENT_SVS_SIMULATION = 4
    const val EVENT_METEOR_STORM = 5
    const val EVENT_GOLD_RUSH = 6
    const val EVENT_SWARM = 7
    const val EVENT_ALLIANCE_DONATE = 8
    
    fun getEventName(id: Int): String = when(id) {
        1 -> "ОХОТА НА ЛЕВИАФАНА"
        2 -> "КОЛЕСО СИНГУЛЯРНОСТИ"
        3 -> "ОБОРОНА АСТЕРОИДА"
        4 -> "СИМУЛЯЦИЯ ВОЙНЫ СЕКТОРОВ"
        5 -> "МЕТЕОРИТНЫЙ ШТОРМ"
        6 -> "ЗОЛОТАЯ ЛИХОРАДКА"
        7 -> "ВТОРЖЕНИЕ РОЯ"
        8 -> "СБОР АЛЬЯНСА"
        else -> "НЕТ ИВЕНТА"
    }
    
    val TROOP_EXO = "Экзо-скелеты"
    val TROOP_STRIKER = "Штурмовики"
    val TROOP_DRONE = "Дроны-снайперы"
    val ADVISOR_NAMES = listOf("Советник по Добыче", "Советник по Бою", "Советник по Науке")
}
