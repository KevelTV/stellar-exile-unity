package com.stellar.exile.ui.viewmodel
import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.stellar.exile.data.repository.GameRepository
class GameViewModelFactory(private val repo: GameRepository) : ViewModelProvider.Factory {
    @Suppress("UNCHECKED_CAST")
    override fun <T : ViewModel> create(modelClass: Class<T>): T =
        if (modelClass.isAssignableFrom(GameViewModel::class.java)) GameViewModel(repo) as T
        else throw IllegalArgumentException("Unknown ViewModel class")
}
