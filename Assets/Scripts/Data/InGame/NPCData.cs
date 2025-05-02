using UnityEngine;

[System.Serializable]
public class NPCData
{
    public string npcName;
    public RaceData race;

    public string preference;
    public bool gotReference;

    public string preferredGender;
    public bool gotPreferredGender;

    public LikeData like1;
    public bool gotLike1;
    public LikeData like2;
    public bool gotLike2;
    public LikeData like3;
    public bool gotLike3;
}
