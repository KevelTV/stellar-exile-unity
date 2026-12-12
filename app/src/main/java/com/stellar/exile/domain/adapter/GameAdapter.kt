package com.stellar.exile.domain.adapter
import com.stellar.exile.domain.command.GameCommand
import com.stellar.exile.domain.model.GameState
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
interface GameAdapter { val state: StateFlow<GameState>; fun processCommand(command: GameCommand); fun updateState(newState: GameState) }
class LocalGameAdapter(initialState: GameState = GameState()) : GameAdapter {
    private val _state = MutableStateFlow(initialState)
    override val state: StateFlow<GameState> = _state
    override fun processCommand(command: GameCommand) { _state.value = command.execute(_state.value) }
    override fun updateState(newState: GameState) { _state.value = newState }
}
