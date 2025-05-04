using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class NPCData
{
    public string firstName;
    public string lastName;
    public string race;

    public string preferredRace;
    public string[] otherPreferredRaces;
    public bool gotPreferredRace = false;

    public string preferredBodyType;
    public bool gotPreferredBodyType = false;

    public string like1;
    public string[] otherLikes1;
    public bool gotLike1 = false;
    public string like2;
    public string[] otherLikes2;
    public bool gotLike2 = false;
    public string like3;
    public string[] otherLikes3;
    public bool gotLike3 = false;
    public Sprite imageMale;
    public Sprite imageFemale;
    public Sprite imageOther;

    public NPCData(string pFirstName,
                   string pLastName,
                   string pRace,
                   string pPreferredRace,
                   string[] pOtherPreferredRaces,
                   string pPreferredBodyType,
                   string pLike1,
                   string pLike2,
                   string pLike3,
                   string[] pOtherLikes1,
                   string[] pOtherLikes2,
                   string[] pOtherLikes3,
                   Sprite pImageMale,
                   Sprite pImageFemale,
                   Sprite pImageOther)
    {
        firstName = pFirstName;
        lastName = pLastName;
        race = pRace;
        preferredRace = pPreferredRace;
        otherPreferredRaces = pOtherPreferredRaces;
        preferredBodyType = pPreferredBodyType;
        like1 = pLike1;
        like2 = pLike2;
        like3 = pLike3;
        otherLikes1 = pOtherLikes1;
        otherLikes2 = pOtherLikes2;
        otherLikes3 = pOtherLikes3;
        imageMale = pImageMale;
        imageFemale = pImageFemale;
        imageOther = pImageOther;
    }
}
