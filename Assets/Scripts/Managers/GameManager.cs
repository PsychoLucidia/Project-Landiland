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


    private void Awake()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(this);
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnGamePause += OnGamePause;
    }

    void OnGamePause()
    {

    }
}

public enum GameState
{
    Menu,
    Game,
    Pause,
    GameOver
}

public enum PauseState
{
    Paused,
    Unpaused
}