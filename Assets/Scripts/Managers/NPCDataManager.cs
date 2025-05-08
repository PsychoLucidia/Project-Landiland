using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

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

    public string[] GetPreferredRaces()
    {
        int amount = Random.Range(7, 14);
        List<string> shuffledRaces = _preferredRace.OrderBy(x => Random.value).ToList();
        
        return shuffledRaces.Take(amount).ToArray();
    }

    public string[] GetLikes()
    {
        int amount = Random.Range(7, 14);
        List<string> likes = new List<string>();

        foreach (var like in _likeData)
        {
            likes.Add(like.like);
        }

        List<string> shuffledLikes = likes.ToList().OrderBy(x => Random.value).ToList();

        return shuffledLikes.Take(amount).ToArray();
    }

    public string[] GetMainLikes()
    {
        int amount = 3;
        List<string> likes = new List<string>();

        foreach (var like in _likeData)
        {
            likes.Add(like.like);
        }

        List<string> shuffledLikes = likes.ToList().OrderBy(x => Random.value).ToList();

        return shuffledLikes.Take(amount).ToArray();
    }
}
