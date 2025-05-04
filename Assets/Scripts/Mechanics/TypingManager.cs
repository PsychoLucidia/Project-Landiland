using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TypingManager : MonoBehaviour
{
    [SerializeField] NPCData _currentNPCData;

    [SerializeField] int _numberOfWords;
    [SerializeField] int _completedWords;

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
        LikeData[] likes = new LikeData[3];
        List<LikeData> selectedLikes = new List<LikeData>();

        for (int i = 0; i < 3; i++)
        {
            do
            {
                likes[i] = DM.GetLikeData();
            }
            while (selectedLikes.Contains(likes[i]));

            selectedLikes.Add(likes[i]);
        }

        NPCData npcData = new NPCData
        (
            raceData.firstName[Random.Range(0, raceData.firstName.Length)],
            raceData.lastName[Random.Range(0, raceData.lastName.Length)],
            raceData.raceName,
            DM.GetPreferredRace(),
            DM.GetPreferredRaces(),
            DM.GetpreferredBodyType(),
            likes[0].like,
            likes[1].like,
            likes[2].like,
            DM.GetLikes(),
            DM.GetLikes(),
            DM.GetLikes(),
            raceData.raceImageMale,
            raceData.raceImageFemale,
            raceData.raceImageOther
        );

        return npcData;
    }

    void OnWordCompleted(string word)
    {
        if (_currentNPCData != null)
        {
            if (_currentNPCData.preferredRace.Equals(word)) _currentNPCData.gotPreferredRace = true;
            else if (_currentNPCData.preferredBodyType.Equals(word)) _currentNPCData.gotPreferredBodyType = true;
            else if (_currentNPCData.like1.Equals(word)) _currentNPCData.gotLike1 = true;
            else if (_currentNPCData.like2.Equals(word)) _currentNPCData.gotLike2 = true;
            else if (_currentNPCData.like3.Equals(word)) _currentNPCData.gotLike3 = true;
        }

        _completedWords++;
        EventsManager.Instance.gameEvents.UpdateNPCData(_currentNPCData);
    }

    void OnWordMissed(string word)
    {
        if (_currentNPCData != null)
        {
            if (_currentNPCData.preferredRace.Equals(word)) _currentNPCData.gotPreferredRace = false;
            else if (_currentNPCData.preferredBodyType.Equals(word)) _currentNPCData.gotPreferredBodyType = false;
            else if (_currentNPCData.like1.Equals(word)) _currentNPCData.gotLike1 = false;
            else if (_currentNPCData.like2.Equals(word)) _currentNPCData.gotLike2 = false;
            else if (_currentNPCData.like3.Equals(word)) _currentNPCData.gotLike3 = false;
        }

        _completedWords++;
        EventsManager.Instance.gameEvents.UpdateNPCData(_currentNPCData);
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
                EStartState();
                break;
            case InterviewParts.Preferences:
                EPreferencesState();
                break;
            case InterviewParts.Likes:
                ELikesState();
                break;
            case InterviewParts.End:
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
        _completedWords = 0;
        _numberOfWords = 0;

        for (int i = 0; i < GameManager.Instance.numberOfNPCs; i++)
        {
            NPCData npcData = GenerateNPCData();
            NPCRegistry.Instance.AddToQueue(npcData);
        }

        yield return new WaitForSeconds(4f);
        EventsManager.Instance.gameEvents.UpdateInterviewPart(InterviewParts.Start);
    }

    void EStartState()
    {
        StartCoroutine(StartCor());
    }

    IEnumerator StartCor()
    {
        _completedWords = 0;
        _numberOfWords = 0;
        
        _currentNPCData = NPCRegistry.Instance.RemoveFromQueue();

        EventsManager.Instance.gameEvents.UpdateNPCData(_currentNPCData);

        yield return new WaitForSeconds(0.5f);
        EventsManager.Instance.gameEvents.UpdateInterviewPart(InterviewParts.Preferences);
    }

    void EPreferencesState()
    {
        StartCoroutine(PreferencesCor());
    }

    IEnumerator PreferencesCor()
    {
        _numberOfWords += 2;
        for (int i = 0; i < 2; i++)
        {
            float randomTime = Random.Range(1.5f, 3f);

            switch (i)
            {
                case 0:
                    WordSpawner.Instance.SpawnWord(_currentNPCData.preferredRace, _currentNPCData); break;
                case 1:
                    WordSpawner.Instance.SpawnWord(_currentNPCData.preferredBodyType, _currentNPCData); break;
            }

            yield return new WaitForSeconds(randomTime);
        }

        while (_completedWords < _numberOfWords)
        {
            yield return null;
        }

        EventsManager.Instance.gameEvents.UpdateInterviewPart(InterviewParts.Likes);
    }

    void ELikesState()
    {
        StartCoroutine(LikesCor());
    }

    IEnumerator LikesCor()
    {
        _numberOfWords += 3;
        for (int i = 0; i < 3; i++)
        {
            float randomTime = Random.Range(1.5f, 3f);
            
            switch (i)
            {
                case 0:
                    WordSpawner.Instance.SpawnWord(_currentNPCData.like1, _currentNPCData); break;
                case 1:
                    WordSpawner.Instance.SpawnWord(_currentNPCData.like2, _currentNPCData); break;
                case 2:
                    WordSpawner.Instance.SpawnWord(_currentNPCData.like3, _currentNPCData); break;
            }

            yield return new WaitForSeconds(randomTime);
        }

        while (_completedWords < _numberOfWords)
        {
            yield return null;
        }

        EventsManager.Instance.gameEvents.UpdateInterviewPart(InterviewParts.End);
    }

    void EEndState()
    {
        StartCoroutine(EndCor());
    }

    IEnumerator EndCor()
    {
        NPCRegistry.Instance.AddToQueueCompleted(_currentNPCData);
        _currentNPCData = null;
        yield return new WaitForSeconds(0.5f);
        
        if (NPCRegistry.Instance.NPCQueueCount > 0)
        {
            EventsManager.Instance.gameEvents.UpdateInterviewPart(InterviewParts.Start);
        }
        else
        {
            StartCoroutine(PrepareForNextScene());
        }
    }

    IEnumerator PrepareForNextScene()
    {
        yield return new WaitForSeconds(0.5f);
        GameSceneManager.Instance.LoadSceneAsync("Match");
    }
}
