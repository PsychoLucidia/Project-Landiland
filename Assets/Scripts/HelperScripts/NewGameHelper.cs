using UnityEngine;

public class NewGameHelper : MonoBehaviour
{
    void Awake()
    {
        if (EventsManager.Instance == null)
            Debug.LogError("NewGameHelper (" + gameObject.name + "): EventsManager instance is null."
            + " Please ensure EventsManager is initialized before this script.");
    }

    public void NewGame()
    {
        EventsManager.Instance.systemEvents.StartNewGame();
    }
}
