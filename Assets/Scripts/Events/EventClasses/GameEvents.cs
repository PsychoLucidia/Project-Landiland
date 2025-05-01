using System;
using UnityEngine;

public class GameEvents
{
    public event Action OnGamePause;
    public void GamePause() => OnGamePause?.Invoke();
}
