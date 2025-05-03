using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class NPCRegistry : MonoBehaviour
{
    public static NPCRegistry Instance { get; private set; }

    [SerializeField] Queue<NPCData> _npcQueue = new Queue<NPCData>();
    [SerializeField] Queue<NPCData> _npcQueueCompleted = new Queue<NPCData>();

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

    public int NPCQueueCount { get { return _npcQueue.Count; } }

    public void AddToQueue(NPCData npcData)
    {
        _npcQueue.Enqueue(npcData);
    }

    public void AddToQueueCompleted(NPCData npcData)
    {
        _npcQueueCompleted.Enqueue(npcData);
        Debug.Log("NPCRegistry(" + gameObject.name + "): Adding to completed queue. Count: " + _npcQueueCompleted.Count);
    }

    public NPCData RemoveFromQueue()
    {
        if (_npcQueue.Count > 0)
        {
            return _npcQueue.Dequeue();
        }

        return null;
    }
}
