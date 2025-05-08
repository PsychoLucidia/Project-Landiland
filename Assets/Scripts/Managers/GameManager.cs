using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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

[DefaultExecutionOrder(-99)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PauseState PauseState { get; private set; } = PauseState.Unpaused;
    public GameState CurrentGameState { get; private set; } = GameState.Menu;

    public int currentDay;

    public int reputation = 100;
    public int numberOfNPCs = 4;
    public int speedModifier;

    private bool _isGameLoading;
    
    [Header("Game Settings")]
    [SerializeField] int _startingReputation = 100;
    [SerializeField] int startingNPCCount = 4;
    
    [Header("Difficulty Modifiers")]
    [SerializeField] int daysUntilNPCIncrease = 3;
    [SerializeField] int daysUntilTextSpeedIncrease = 5;

    [Header("Debug")]
    [SerializeField] int increaseNPCCount = 5;
    [SerializeField] int increaseTextSpeed = 5;

    #region Unity Lifecycle Methods
    void Awake()
    {
        SingletonInit();
    }

    void OnEnable()
    {
        var EM = EventsManager.Instance;

        EM.gameEvents.OnGamePause += OnGamePause;
        EM.gameEvents.OnGameStateChanged += OnGameStateChanged;
        EM.gameEvents.OnNextLevel += NextLevel;
        EM.systemEvents.IsStartNewGame += StartNewGame;
        EM.systemEvents.IsGameLoading += OnGameLoading;
    }

    void OnDisable()
    {
        var EM = EventsManager.Instance;
        
        EM.gameEvents.OnGamePause -= OnGamePause;
        EM.gameEvents.OnGameStateChanged -= OnGameStateChanged;
        EM.gameEvents.OnNextLevel -= NextLevel;
        EM.systemEvents.IsStartNewGame -= StartNewGame;
        EM.systemEvents.IsGameLoading -= OnGameLoading;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (SceneManager.GetSceneByName("MainMenu").isLoaded || _isGameLoading) return;
            GameSceneManager.Instance.LoadSceneAsync("MainMenu");
        }
    }
    #endregion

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

    #region Event Callbacks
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

    void NextLevel()
    {
        currentDay++;
        increaseNPCCount++;
        increaseTextSpeed++;

        if (increaseNPCCount >= daysUntilNPCIncrease)
        {
            increaseNPCCount = 0;
            numberOfNPCs += 2;
        }
        if (increaseTextSpeed >= daysUntilTextSpeedIncrease)
        {
            increaseTextSpeed = 0;
            speedModifier++;
        }
    }

    void StartNewGame()
    {
        currentDay = 1;
        reputation = _startingReputation;
        numberOfNPCs = startingNPCCount;
        speedModifier = 0;
        increaseNPCCount = 0;
        increaseTextSpeed = 0;
    }

    void OnGameLoading(bool isLoading)
    {
        _isGameLoading = isLoading;
    }
    #endregion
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