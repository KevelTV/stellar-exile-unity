package com.stellar.exile

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.viewModels
import androidx.compose.runtime.*
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import com.stellar.exile.ui.screen.PrologueScreen
import com.stellar.exile.ui.theme.StellarTheme
import com.stellar.exile.ui.viewmodel.GameViewModel
import com.stellar.exile.ui.viewmodel.GameViewModelFactory
import com.stellar.exile.utils.HapticFeedback
import kotlinx.coroutines.delay

class MainActivity : ComponentActivity() {
    private val viewModel: GameViewModel by viewModels { GameViewModelFactory((application as StellarApp).repository) }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            StellarTheme {
                val gameState by viewModel.gameState.collectAsStateWithLifecycle()
                var firstEmission by remember { mutableStateOf(true) }

                LaunchedEffect(Unit) { viewModel.loadGame() }

                LaunchedEffect(gameState) {
                    // Пропускаем стартовое состояние, чтобы не затереть сохранение
                    if (firstEmission) {
                        firstEmission = false
                        return@LaunchedEffect
                    }
                    delay(500) // сохраняем, только когда состояние "успокоилось"
                    viewModel.saveGame()
                }

                PrologueScreen(viewModel = viewModel, state = gameState, onRestart = {})
            }
        }
    }

    override fun onDestroy() {
        super.onDestroy()
        HapticFeedback.release()
    }
}
