using UnityEngine;
using TMPro;
using System;

public class NPCViewerMatch : MonoBehaviour
{
    public event Action<Sprite> OnImageChanged;

    [SerializeField] TextMeshProUGUI _nameText;
    [SerializeField] TextMeshProUGUI _raceText;
    [SerializeField] TextMeshProUGUI _preferredRaceText;
    [SerializeField] TextMeshProUGUI _preferredBodyTypeText;
    [SerializeField] TextMeshProUGUI _likesText;
    
    public void UpdateNPCData(NPCData pNPCData)
    {
        string like1 = "???";
        string like2 = "???";
        string like3 = "???";
    
        if (pNPCData != null)
        {
            if (pNPCData.gotLike1) like1 = pNPCData.like1;
            if (pNPCData.gotLike2) like2 = pNPCData.like2;
            if (pNPCData.gotLike3) like3 = pNPCData.like3;
        }

        _nameText.text = "Name: " + pNPCData.firstName + " " + pNPCData.lastName;
        _raceText.text = "Race: " + pNPCData.race;
        
        if (pNPCData.gotPreferredRace) _preferredRaceText.text = "Preferred Race: " + pNPCData.preferredRace;
        else _preferredRaceText.text = "Preferred Race: ???";
        
        if (pNPCData.gotPreferredBodyType) _preferredBodyTypeText.text = "Preferred Body Type: " + pNPCData.preferredBodyType;
        else _preferredBodyTypeText.text = "Preferred Body Type: ???";
        
        _likesText.text = $"Likes:\n{like1}\n{like2}\n{like3}";

        if (pNPCData.preferredBodyType.Equals("Masculine"))
        {
            OnImageChanged?.Invoke(pNPCData.imageFemale);
        }
        else if (pNPCData.preferredBodyType.Equals("Feminine"))
        {
            OnImageChanged?.Invoke(pNPCData.imageMale);
        }
        else if (pNPCData.preferredBodyType.Equals("Androgynous"))
        {
            OnImageChanged?.Invoke(pNPCData.imageOther);
        }
    }
}
