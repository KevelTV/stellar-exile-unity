package com.stellar.exile.ui.screen
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.stellar.exile.core.GameConfig
import com.stellar.exile.domain.model.GameState
import com.stellar.exile.ui.viewmodel.GameViewModel
@Composable fun PrologueScreen(viewModel: GameViewModel, state: GameState) {
    Column(Modifier.fillMaxSize().background(Color(0xFF0F111A)).padding(16.dp),
        horizontalAlignment = Alignment.CenterHorizontally, verticalArrangement = Arrangement.Center) {
        Text("Stellar Exile: Last Orbit", color = Color.White, fontSize = 26.sp, fontWeight = FontWeight.Bold)
        Spacer(Modifier.height(8.dp))
        Text("День 0. Системы жизнеобеспечения повреждены.\nЗапустите реактор.", color = Color.Gray, fontSize = 14.sp)
        Spacer(Modifier.height(32.dp))
        Text("ЭНЕРГИЯ: ${state.energy.toInt()} / ${GameConfig.MAX_ENERGY.toInt()}", color = Color.Cyan)
        LinearProgressIndicator(progress = { state.energy / GameConfig.MAX_ENERGY },
            modifier = Modifier.fillMaxWidth().height(16.dp), color = Color.Cyan, trackColor = Color.DarkGray)
        Spacer(Modifier.height(16.dp))
        Text("ТОПЛИВО: ${state.resources.fuel.toInt()}", color = Color.Yellow)
        Text("КИСЛОРОД: ${state.resources.oxygen.toInt()}%", color = Color(0xFF81D4FA))
        Spacer(Modifier.height(48.dp))
        Button(onClick = { viewModel.onAddFuelClicked() },
            enabled = state.resources.fuel > 0 && !state.isReactorOnline,
            modifier = Modifier.fillMaxWidth().height(56.dp),
            colors = ButtonDefaults.buttonColors(containerColor = Color(0xFFE53935))) {
            Text("ЗАПУСТИТЬ РЕАКТОР", fontSize = 18.sp)
        }
        Spacer(Modifier.height(16.dp))
        if (state.isReactorOnline && !state.isGameOver)
            Text("СИСТЕМЫ ОНЛАЙН.", color = Color.Green, fontWeight = FontWeight.Bold)
        if (state.isGameOver) Text("ЭНЕРГИЯ ИСЧЕРПАНА.", color = Color.Red, fontWeight = FontWeight.Bold)
    }
}
