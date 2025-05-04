using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class NPCRegistry : MonoBehaviour
{
    public static NPCRegistry Instance { get; private set; }

    private Queue<NPCData> _npcQueue = new Queue<NPCData>();
    private Queue<NPCData> _npcQueueCompleted = new Queue<NPCData>();
    private Queue<NPCMatchHolder> _npcMatches = new Queue<NPCMatchHolder>();

    void Awake()
    {
        SingletonInit();
    }

    void SingletonInit()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        EventsManager.Instance.systemEvents.IsStartNewGame += OnStartNewGame;
    }

    void OnDisable()
    {
        EventsManager.Instance.systemEvents.IsStartNewGame -= OnStartNewGame;
    }

    void OnDestroy()
    {
        EventsManager.Instance.systemEvents.IsStartNewGame -= OnStartNewGame;
    }

    public int NPCQueueCount { get { return _npcQueue.Count; } }
    public int NPCQueueCompletedCount { get { return _npcQueueCompleted.Count; } }
    public int NPCMatchesCount { get { return _npcMatches.Count; } }

    public void AddToQueue(NPCData npcData)
    {
        _npcQueue.Enqueue(npcData);
    }

    public void AddToQueueCompleted(NPCData npcData)
    {
        _npcQueueCompleted.Enqueue(npcData);
        Debug.Log("NPCRegistry(" + gameObject.name + "): Adding to completed queue. Count: " + _npcQueueCompleted.Count);
    }

    public void AddToMatches(NPCMatchHolder npcMatchHolder)
    {
        _npcMatches.Enqueue(npcMatchHolder);
        Debug.Log("NPCRegistry(" + gameObject.name + "): Adding to matches queue. Count: " + _npcMatches.Count);
        Debug.Log("NPCRegistry(" + gameObject.name + "): Name 1: " + npcMatchHolder.data1.firstName + " Name 2: " + npcMatchHolder.data2.firstName);
    }

    public NPCMatchHolder RemoveFromMatches()
    {
        if (_npcMatches.Count > 0)
        {
            return _npcMatches.Dequeue();
        }

        return null;
    }

    public NPCData RemoveFromQueue()
    {
        if (_npcQueue.Count > 0)
        {
            return _npcQueue.Dequeue();
        }

        return null;
    }

    public NPCData RemoveFromQueueCompleted()
    {
        if (_npcQueueCompleted.Count > 0)
        {
            return _npcQueueCompleted.Dequeue();
        }

        return null;
    }

    void OnStartNewGame()
    {
        _npcQueue.Clear();
        _npcQueueCompleted.Clear();
    }
}
