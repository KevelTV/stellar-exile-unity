package com.stellar.exile.core
object GameConfig {
    const val TICK_INTERVAL_MS = 1000L
    const val REACTOR_UPGRADE_COST_BASE = 500
    
    // Биолаборатория
    val BIO_UPGRADES = listOf("Усиленные Экзо-скелеты (+10% Урон)", "Пси-стабильность (+Защита)", "Гипер-метаболизм (+Добыча)")
    const val BIO_UPGRADE_COST = 1000
    
    // Промзона
    val INDUSTRIAL_ZONES = listOf("Завод", "Реактор", "Склад")
    const val ZONE_CAPTURE_COST = 2000
}
