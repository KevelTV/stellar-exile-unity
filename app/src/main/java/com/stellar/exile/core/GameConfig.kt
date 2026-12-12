package com.stellar.exile.core
object GameConfig {
    const val TICK_INTERVAL_MS = 1000L
    const val REACTOR_UPGRADE_COST_BASE = 500
    
    // Календарь (Симуляция недели)
    val CALENDAR_EVENTS = listOf(
        "Пн: Охота", "Вт: Колесо", "Ср: Оборона", "Чт: Охота", "Пт: Колесо", "Сб: Оборона", "Вс: Всё сразу!"
    )
    
    // Карта Mergeventure
    val MERGE_ZONES = listOf("Туман 1", "Туман 2", "Туман 3", "Туман 4", "Ядро")
}
