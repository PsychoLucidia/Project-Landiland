using System.Collections;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.SceneManagement;


[DefaultExecutionOrder(-50)]
public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance;

    [SerializeField] Scene currentScene;
    [SerializeField] Scene previousScene;
    [SerializeField] bool _isLoading = false;

    private Coroutine _loadCoroutine;

    void Awake()
    {
        SingletonInit();   
    }

    void OnEnable()
    {
        var EM = EventsManager.Instance;
        EM.systemEvents.IsGameLoading += OnGameLoading;
    }

    void OnDisable()
    {
        var EM = EventsManager.Instance;
        EM.systemEvents.IsGameLoading -= OnGameLoading;
    }

    void OnDestroy()
    {
        var EM = EventsManager.Instance;
        EM.systemEvents.IsGameLoading -= OnGameLoading;
    }

    void SingletonInit()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(this);
    }

    public void LoadSceneAsync(string pSceneName)
    {
        _loadCoroutine = StartCoroutine(AsyncLoadScene(pSceneName));
    }

    public void LoadSceneAsyncAdditive(string pSceneName)
    {
        _loadCoroutine = StartCoroutine(AsyncLoadSceneAdditive(pSceneName));
    }

    IEnumerator AsyncLoadScene(string pSceneName)
    {
        previousScene = currentScene;
        EventsManager.Instance.gameEvents.GameStateChanged(GameState.PreLoading);
        LoadingScreenInstance.Instance.OpenLoadingScreen();
        yield return new WaitUntil(() => _isLoading);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(pSceneName);
        EventsManager.Instance.gameEvents.GameStateChanged(GameState.Loading);
        while (asyncLoad.progress <= 0.9f)
        {
            yield return null;
        }
        asyncLoad.allowSceneActivation = false;


        currentScene = SceneManager.GetSceneByName(pSceneName);
        SceneManager.SetActiveScene(currentScene);
        EventsManager.Instance.gameEvents.GameStateChanged(GameState.PostLoading);
        LoadingScreenInstance.Instance.CloseLoadingScreen();
        yield return new WaitUntil(() => !_isLoading);
        asyncLoad.allowSceneActivation = true;
        EventsManager.Instance.gameEvents.GameStateChanged(GameState.Game);
        _loadCoroutine = null;
    }

    IEnumerator AsyncLoadSceneAdditive(string pSceneName)
    {
        previousScene = currentScene;
        EventsManager.Instance.gameEvents.GameStateChanged(GameState.PreLoading);
        yield return new WaitUntil(() => _isLoading);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(pSceneName, LoadSceneMode.Additive);
        EventsManager.Instance.gameEvents.GameStateChanged(GameState.Loading);
        while (asyncLoad.progress <= 0.9f)
        {
            yield return null;
        }

        AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(previousScene);
        while (asyncUnload.progress <= 0.9f)
        {
            yield return null;
        }

        asyncLoad.allowSceneActivation = false;

        currentScene = SceneManager.GetSceneByName(pSceneName);
        SceneManager.SetActiveScene(currentScene);
        EventsManager.Instance.gameEvents.GameStateChanged(GameState.PostLoading);

        yield return new WaitUntil(() => !_isLoading);
        EventsManager.Instance.gameEvents.GameStateChanged(GameState.Game);
        asyncLoad.allowSceneActivation = true;
        _loadCoroutine = null;
    }

    #region Event Callbacks
    void OnGameLoading(bool pIsLoading)
    {
        _isLoading = pIsLoading;
    }
    #endregion
}
