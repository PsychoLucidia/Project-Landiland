using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatcherManager : MonoBehaviour
{
    public static MatcherManager Instance { get; private set; }

    [SerializeField] NPCViewerMatch npcViewerMatch;
    [SerializeField] NPCViewerMatch npcViewerMatch2;

    [SerializeField] List<NPCData> npcDataList = new List<NPCData>();
    [SerializeField] List<NPCData> npcDataList2 = new List<NPCData>();

    [SerializeField] int _list1NPCIndex = 0;
    [SerializeField] int _list2NPCIndex = 0;

    [SerializeField] MatchmakingParts _currentPart = MatchmakingParts.None;

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(this); }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        int count = NPCRegistry.Instance.NPCQueueCompletedCount;
        for (int i = 0; i < count; i++)
        {
            NPCData data = NPCRegistry.Instance.RemoveFromQueueCompleted();

            if (i % 2 == 0)
            {
                npcDataList.Add(data);
            }
            else
            {
                npcDataList2.Add(data);
            }
        }

        npcViewerMatch.UpdateNPCData(npcDataList[0]);
        _list1NPCIndex = 0;
        npcViewerMatch2.UpdateNPCData(npcDataList2[0]);
        _list2NPCIndex = 0;

        EventsManager.Instance.gameEvents.UpdateMatchmakingPart(MatchmakingParts.Prepare);
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnUpdateMatchmakingPart += OnMatchmakingPartChanged;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnUpdateMatchmakingPart -= OnMatchmakingPartChanged;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnUpdateMatchmakingPart -= OnMatchmakingPartChanged;
    }

    public void NextNPClistOne()
    {
        if (npcDataList.Count <= 1)
        {
            return;
        }

        _list1NPCIndex++;
        if (_list1NPCIndex >= npcDataList.Count)
        {
            _list1NPCIndex = 0;
        }
        npcViewerMatch.UpdateNPCData(npcDataList[_list1NPCIndex]);
    }

    public void NextNPClistTwo()
    {
        if (npcDataList2.Count <= 1)
        {
            return;
        }
        
        _list2NPCIndex++;
        if (_list2NPCIndex >= npcDataList2.Count)
        {
            _list2NPCIndex = 0;
        }
        npcViewerMatch2.UpdateNPCData(npcDataList2[_list2NPCIndex]);
    }
 
    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMatchmakingPartChanged(MatchmakingParts part)
    {
        _currentPart = part;

        switch (_currentPart)
        {
            case MatchmakingParts.Prepare:
                EPrepareState();
                break;
            case MatchmakingParts.Start:
                EStartState();
                break;
            case MatchmakingParts.Select:
                ESelectState();
                break;
            case MatchmakingParts.End:
                EEndState();
                break;
        }
    }

    void EPrepareState()
    {
        StartCoroutine(PrepareCor());
    }

    IEnumerator PrepareCor()
    {
        EventsManager.Instance.gameEvents.ButtonToggle(false);
        yield return new WaitForSeconds(2f);
        EventsManager.Instance.gameEvents.UpdateMatchmakingPart(MatchmakingParts.Select);
    }

    void EStartState()
    {
        StartCoroutine(StartCor());
    }

    IEnumerator StartCor()
    {
        yield return new WaitForSeconds(0.5f);
        EventsManager.Instance.gameEvents.UpdateMatchmakingPart(MatchmakingParts.Select);
    }

    void ESelectState()
    {
        EventsManager.Instance.gameEvents.ButtonToggle(true);
    }

    void EEndState()
    {
        StartCoroutine(EndCor());
    }

    IEnumerator EndCor()
    {
        EventsManager.Instance.gameEvents.ButtonToggle(false);
        EventsManager.Instance.gameEvents.ShowMatchmakingUI(false);
        yield return new WaitForSeconds(0.5f);

        NPCRegistry.Instance.AddToMatches(new NPCMatchHolder(npcDataList[_list1NPCIndex], npcDataList2[_list2NPCIndex]));

        npcDataList.RemoveAt(_list1NPCIndex);
        npcDataList2.RemoveAt(_list2NPCIndex);

        _list1NPCIndex = 0;
        _list2NPCIndex = 0;


        if (npcDataList.Count > 0 && npcDataList2.Count > 0)
        {
            npcViewerMatch.UpdateNPCData(npcDataList[_list1NPCIndex]);
            npcViewerMatch2.UpdateNPCData(npcDataList2[_list2NPCIndex]);
            EventsManager.Instance.gameEvents.UpdateMatchmakingPart(MatchmakingParts.Start);
        }
        else
        {
            StartCoroutine(PrepareForNextScene());
        }
    }

    IEnumerator PrepareForNextScene()
    {
        yield return new WaitForSeconds(0.5f);
        GameSceneManager.Instance.LoadSceneAsync("Simulation");
    }

    public int List1NPCCount => npcDataList.Count;
    public int List2NPCCount => npcDataList2.Count;
}
