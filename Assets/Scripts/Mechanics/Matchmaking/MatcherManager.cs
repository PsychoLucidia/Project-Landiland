using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatcherManager : MonoBehaviour
{
    [SerializeField] NPCViewerMatch npcViewerMatch;
    [SerializeField] NPCViewerMatch npcViewerMatch2;

    [SerializeField] List<NPCData> npcDataList = new List<NPCData>();
    [SerializeField] List<NPCData> npcDataList2 = new List<NPCData>();

    [SerializeField] int _list1NPCIndex = 0;
    [SerializeField] int _list2NPCIndex = 0;

    [SerializeField] MatchmakingParts _currentPart = MatchmakingParts.None;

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

        // EventsManager.Instance.gameEvents.UpdateMatchmakingPart(MatchmakingParts.Prepare);
    }

    public void NextNPClistOne()
    {
        _list1NPCIndex++;
        if (_list1NPCIndex >= npcDataList.Count)
        {
            _list1NPCIndex = 0;
        }
        npcViewerMatch.UpdateNPCData(npcDataList[_list1NPCIndex]);
    }

    public void NextNPClistTwo()
    {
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
                break;
            case MatchmakingParts.Select:
                break;
            case MatchmakingParts.End:
                break;
        }
    }

    void EPrepareState()
    {

    }

    IEnumerator PrepareCor()
    {


        EventsManager.Instance.gameEvents.ButtonToggle(false);
        yield return new WaitForSeconds(2f);
        EventsManager.Instance.gameEvents.UpdateMatchmakingPart(MatchmakingParts.Select);
    }
}
