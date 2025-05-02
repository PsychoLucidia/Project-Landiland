using UnityEngine;

[DefaultExecutionOrder(-100)]
public class NPCDataManager : MonoBehaviour
{
    public static NPCDataManager Instance { get; private set; }

    [SerializeField] RaceData[] _raceData;
    [SerializeField] LikeData[] _likeData;
    [SerializeField] SexualityData[] _sexualityData;
    [SerializeField] string[] _preferredBodyTypes;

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
        _sexualityData = Resources.LoadAll<SexualityData>("Sexuality");
    }

    public LikeData GetLikeData()
    {
        return _likeData[Random.Range(0, _likeData.Length)];
    }

    public RaceData GetRaceData()
    {
        return _raceData[Random.Range(0, _raceData.Length)];
    }
}
