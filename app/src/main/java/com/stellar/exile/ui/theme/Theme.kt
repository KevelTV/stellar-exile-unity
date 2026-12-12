package com.stellar.exile.ui.theme
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.darkColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color
private val DarkColors = darkColorScheme(
    primary = Color(0xFF00E5FF), secondary = Color(0xFFE53935),
    background = Color(0xFF0F111A), surface = Color(0xFF1A1D29),
    onPrimary = Color.Black, onBackground = Color.White, onSurface = Color.White
)
@Composable fun StellarTheme(content: @Composable () -> Unit) = MaterialTheme(colorScheme = DarkColors, content = content)
