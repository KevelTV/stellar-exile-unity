package com.stellar.exile

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.viewModels
import androidx.compose.runtime.*
import com.stellar.exile.ui.screen.PrologueScreen
import com.stellar.exile.ui.theme.StellarTheme
import com.stellar.exile.ui.viewmodel.GameViewModel
import com.stellar.exile.ui.viewmodel.GameViewModelFactory

class MainActivity : ComponentActivity() {
    private val viewModel: GameViewModel by viewModels { GameViewModelFactory((application as StellarApp).repository) }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            StellarTheme {
                val gameState by viewModel.gameState.collectAsState()
                LaunchedEffect(Unit) { viewModel.loadGame() }
                
                PrologueScreen(viewModel = viewModel, state = gameState, onRestart = {})
                LaunchedEffect(gameState) { viewModel.saveGame() }
            }
        }
    }
}
