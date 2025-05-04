using UnityEngine;

public class GameSceneManagerHelper : MonoBehaviour
{
    void Awake()
    {
        if (GameSceneManager.Instance == null)
            Debug.LogError("GameSceneManagerHelper (" + gameObject.name + "): GameSceneManager instance is null."
            + " Please ensure GameSceneManager is initialized before this script.");
    }

    public void LoadSceneAsync(string sceneName)
    {
        if (GameSceneManager.Instance != null)
        {

            GameSceneManager.Instance.LoadSceneAsync(sceneName);
        }
        else
        {
            Debug.LogError("GameSceneManagerHelper (" + gameObject.name + "): GameSceneManager instance is null."
            + " Please ensure GameSceneManager is initialized before this script.");
        }
    }

    public void LoadSceneAsyncAdditive(string sceneName)
    {
        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.LoadSceneAsyncAdditive(sceneName);
        }
        else
        {
            Debug.LogError("GameSceneManagerHelper (" + gameObject.name + "): GameSceneManager instance is null."
            + " Please ensure GameSceneManager is initialized before this script.");
        }
    }
}
