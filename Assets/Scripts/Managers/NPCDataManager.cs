using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class NPCDataManager : MonoBehaviour
{
    public static NPCDataManager Instance { get; private set; }

    [SerializeField] RaceData[] _raceData;
    [SerializeField] LikeData[] _likeData;
    [SerializeField] string[] _preferredRace;
    [SerializeField] string[] _preferredBodyType;

    void Awake()
    {
        SingletonInit();
        LoadNPCData();
    }

    void SingletonInit()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(this);

    }

    void LoadNPCData()
    {
        _likeData = Resources.LoadAll<LikeData>("Likes");
        _raceData = Resources.LoadAll<RaceData>("Races");

        List<string> raceTypes = new List<string>();
        foreach (var bodyType in _raceData)
        {
            raceTypes.Add(bodyType.raceName);
        }
        _preferredRace = raceTypes.ToArray();
    }

    public LikeData GetLikeData()
    {
        return _likeData[Random.Range(0, _likeData.Length)];
    }

    public RaceData GetRaceData()
    {
        return _raceData[Random.Range(0, _raceData.Length)];
    }

    public string GetpreferredBodyType()
    {
        return _preferredBodyType[Random.Range(0, _preferredBodyType.Length)];
    }

    public string GetPreferredRace()
    {
        return _preferredRace[Random.Range(0, _preferredRace.Length)];
    }
}
