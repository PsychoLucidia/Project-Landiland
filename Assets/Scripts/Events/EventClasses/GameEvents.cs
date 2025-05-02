using System;
using UnityEngine;

public class GameEvents
{
    public event Action<PauseState> OnGamePause;
    public void GamePause(PauseState pauseState) => OnGamePause?.Invoke(pauseState);

    public event Action<GameState> OnGameStateChanged;
    public void GameStateChanged(GameState gameState) => OnGameStateChanged?.Invoke(gameState);
}
