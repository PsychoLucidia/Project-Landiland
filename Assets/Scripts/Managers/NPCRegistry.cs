using System.Collections.Generic;
using UnityEngine;

public class NPCRegistry : MonoBehaviour
{
    public static NPCRegistry Instance { get; private set; }

    [SerializeField] Queue<NPCData> _npcQueue = new Queue<NPCData>();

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

    public void AddToQueue(NPCData npcData)
    {
        _npcQueue.Enqueue(npcData);
    }
}
