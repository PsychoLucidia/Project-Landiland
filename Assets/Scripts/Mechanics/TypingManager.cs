using System.Collections.Generic;
using UnityEngine;

public class TypingManager : MonoBehaviour
{
    private NPCData _data;

    [SerializeField] List<NPCData> _npcDatas = new List<NPCData>();

    [SerializeField] InterviewParts _interviewPart = InterviewParts.None;

    void Start()
    {
        EventsManager.Instance.gameEvents.UpdateInterviewPart(InterviewParts.Prepare);
    }

    void OnEnable()
    {
        var EM = EventsManager.Instance;
        EM.gameEvents.OnWordCompleted += OnWordCompleted;
        EM.gameEvents.OnWordMissed += OnWordMissed;
        EM.gameEvents.OnUpdateInterviewPart += OnInterviewStateChanged;
    }

    void OnDisable()
    {
        var EM = EventsManager.Instance;
        EM.gameEvents.OnWordCompleted -= OnWordCompleted;
        EM.gameEvents.OnWordMissed -= OnWordMissed;
        EM.gameEvents.OnUpdateInterviewPart -= OnInterviewStateChanged;
    }

    void OnDestroy()
    {
        var EM = EventsManager.Instance;
        EM.gameEvents.OnWordCompleted -= OnWordCompleted;
        EM.gameEvents.OnWordMissed -= OnWordMissed;
        EM.gameEvents.OnUpdateInterviewPart -= OnInterviewStateChanged;
    }

    NPCData GenerateNPCData()
    {
        var DM = NPCDataManager.Instance;

        RaceData raceData = DM.GetRaceData();
        LikeData likeData1 = DM.GetLikeData();
        LikeData likeData2 = DM.GetLikeData();
        LikeData likeData3 = DM.GetLikeData();

        NPCData npcData = new NPCData
        (
            raceData.firstName[Random.Range(0, raceData.firstName.Length)],
            raceData.lastName[Random.Range(0, raceData.lastName.Length)],
            raceData.raceName,
            DM.GetPreferredRace(),
            DM.GetpreferredBodyType(),
            likeData1.like,
            likeData2.like,
            likeData3.like,
            likeData1.otherLikes,
            likeData2.otherLikes,
            likeData3.otherLikes
        );

        return npcData;
    }

    void OnWordCompleted(string word)
    {
        if (_data != null)
        {
            if (_data.preferredRace.Equals(word)) _data.gotPreferredRace = true;
            else if (_data.preferredBodyType.Equals(word)) _data.gotPreferredBodyType = true;
            else if (_data.like1.Equals(word)) _data.gotLike1 = true;
            else if (_data.like2.Equals(word)) _data.gotLike2 = true;
            else if (_data.like3.Equals(word)) _data.gotLike3 = true;
        }
    }

    void OnWordMissed(string word)
    {
        if (_data != null)
        {
            if (_data.preferredRace.Equals(word)) _data.gotPreferredRace = false;
            else if (_data.preferredBodyType.Equals(word)) _data.gotPreferredBodyType = false;
            else if (_data.like1.Equals(word)) _data.gotLike1 = false;
            else if (_data.like2.Equals(word)) _data.gotLike2 = false;
            else if (_data.like3.Equals(word)) _data.gotLike3 = false;
        }
    }

    void OnInterviewStateChanged(InterviewParts state)
    {
        _interviewPart = state;

        switch (state)
        {
            case InterviewParts.Prepare:
                EPrepareState();
                break;
            case InterviewParts.Start:
                break;
        }
    }

    void EPrepareState()
    {
        for (int i = 0; i < GameManager.Instance.numberOfNPCs; i++)
        {
            _npcDatas.Add(GenerateNPCData());
        }
    }
}
