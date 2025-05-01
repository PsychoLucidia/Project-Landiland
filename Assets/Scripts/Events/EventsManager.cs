using UnityEngine;

public class EventsManager : MonoBehaviour
{
    public static EventsManager Instance;

    public GameEvents gameEvents;

    void Awake()
    {
        ClassInitialization();

        gameEvents = new GameEvents();
    }

    /// <summary>
    /// Initializes the singleton instance of the EventsManager.
    /// Logs a message if an instance already exists.
    /// Ensures that the EventsManager persists across scene loads.
    /// </summary>
    void ClassInitialization()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(this);
    }
}
