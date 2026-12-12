package com.stellar.exile

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.viewModels
import androidx.compose.runtime.*
import androidx.compose.ui.platform.LocalContext
import com.stellar.exile.ui.screen.MainMenuScreen
import com.stellar.exile.ui.screen.PrologueScreen
import com.stellar.exile.ui.screen.SplashScreen
import com.stellar.exile.ui.theme.StellarTheme
import com.stellar.exile.ui.viewmodel.GameViewModel
import com.stellar.exile.ui.viewmodel.GameViewModelFactory

class MainActivity : ComponentActivity() {
    private val viewModel: GameViewModel by viewModels { GameViewModelFactory((application as StellarApp).repository) }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            StellarTheme {
                var screenState by remember { mutableStateOf(0) }
                val gameState by viewModel.gameState.collectAsState()
                val context = LocalContext.current

                when (screenState) {
                    0 -> SplashScreen(onFinished = { screenState = 1 })
                    1 -> MainMenuScreen(context, viewModel, onStartGame = { viewModel.loadGame(); screenState = 2 })
                    2 -> {
                        PrologueScreen(
                            viewModel = viewModel, 
                            state = gameState, 
                            onRestart = { screenState = 1 }
                        )
                        LaunchedEffect(gameState) { viewModel.saveGame() }
                    }
                }
            }
        }
    }
}
