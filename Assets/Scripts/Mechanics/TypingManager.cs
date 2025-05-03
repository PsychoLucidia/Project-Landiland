using UnityEngine;

public class TypingManager : MonoBehaviour
{
    private NPCData _data;

    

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
}
