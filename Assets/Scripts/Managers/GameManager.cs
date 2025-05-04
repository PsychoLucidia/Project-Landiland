using System;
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

    public PauseState PauseState { get; private set; } = PauseState.Unpaused;
    public GameState CurrentGameState { get; private set; } = GameState.Menu;

    public int currentDay;

    public int reputation = 100;
    
    [SerializeField] int _startingReputation = 100;
    [SerializeField] int difficultyModifier = 0;

    public int numberOfNPCs = 4;

    void Awake()
    {
        SingletonInit();
    }

    void OnEnable()
    {
        var EM = EventsManager.Instance;

        EM.gameEvents.OnGamePause += OnGamePause;
        EM.gameEvents.OnGameStateChanged += OnGameStateChanged;
        EM.systemEvents.IsStartNewGame += StartNewGame;
    }

    void OnDisable()
    {
        var EM = EventsManager.Instance;
        
        EM.gameEvents.OnGamePause -= OnGamePause;
        EM.gameEvents.OnGameStateChanged -= OnGameStateChanged;
        EM.systemEvents.IsStartNewGame -= StartNewGame;
    }

    void OnGamePause(PauseState pauseState)
    {
        if (pauseState == PauseState.Paused)
        {
            Time.timeScale = 0f;
            PauseState = PauseState.Paused;
        }
        else if (pauseState == PauseState.Unpaused)
        {
            Time.timeScale = 1f;
            PauseState = PauseState.Unpaused;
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

    void StartNewGame()
    {
        currentDay = 1;
        reputation = _startingReputation;
    }

    void SingletonInit()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(this);
    }

    public void SetReputation(int rep)
    {
        reputation = Mathf.Clamp(reputation + rep, 0, 100);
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