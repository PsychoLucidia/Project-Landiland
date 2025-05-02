using System.Collections.Generic;
using UnityEngine;

/*
 * CLASS NAME: GameManager
 * 
 * Description: Handles the overall state of the game
 *
 * Base Class: 
 *              
 * Notes: 
 * 
 * Author: PsychoLucidia
 */

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] GameState _currentGameState;
    public GameState CurrentGameState
    {
        get => _currentGameState;
        private set {}
    }

    void Awake()
    {
        SingletonInit();
    }

    void OnEnable()
    {
        var EM = EventsManager.Instance;

        EM.gameEvents.OnGamePause += OnGamePause;
        EM.gameEvents.OnGameStateChanged += OnGameStateChanged;
    }

    void OnDisable()
    {
        var EM = EventsManager.Instance;
        
        EM.gameEvents.OnGamePause -= OnGamePause;
        EM.gameEvents.OnGameStateChanged -= OnGameStateChanged;
    }

    void OnDestroy()
    {
        var EM = EventsManager.Instance;
        
        EM.gameEvents.OnGamePause -= OnGamePause;
        EM.gameEvents.OnGameStateChanged -= OnGameStateChanged;
    }

    void OnGamePause(PauseState pauseState)
    {
        if (pauseState == PauseState.Paused)
        {
            Time.timeScale = 0f;
        }
        else if (pauseState == PauseState.Unpaused)
        {
            Time.timeScale = 1f;
        }
    }

    void OnGameStateChanged(GameState gameState)
    {
        switch (gameState)
        {
            case GameState.Menu:
                // Handle menu state
                break;
            case GameState.Game:
                // Handle game state
                break;
            case GameState.GameOver:
                // Handle game over state
                break;
        }
    }

    void SingletonInit()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(this);
    }
}

public enum GameState
{
    Menu,
    PreLoading,
    Loading,
    PostLoading,
    Game,
    GameOver
}

public enum PauseState
{
    Paused,
    Unpaused
}