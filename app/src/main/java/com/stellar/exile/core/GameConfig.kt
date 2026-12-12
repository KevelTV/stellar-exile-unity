package com.stellar.exile.core
object GameConfig {
    const val TICK_INTERVAL_MS = 1000L
    const val REACTOR_UPGRADE_COST_BASE = 500
    const val TRAINING_CAMP_UNLOCK_LEVEL = 5
    
    // Календарь событий
    val CALENDAR_EVENTS = listOf(
        "Пн: Охота на Левиафана",
        "Вт: Колесо Сингулярности",
        "Ср: Оборона Базы",
        "Чт: Охота на Левиафана",
        "Пт: Колесо Сингулярности",
        "Сб: Оборона Базы",
        "Вс: Всё сразу!"
    )
    
    // Подарки
    const val GIFT_COST = 50 // Стоимость подарка (золото)
    const val POPULARITY_PER_LIKE = 1
}
