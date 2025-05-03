using TMPro;
using UnityEditor.PackageManager;
using UnityEngine;

public class NPCViewer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _nameText;
    [SerializeField] TextMeshProUGUI _raceText;
    [SerializeField] TextMeshProUGUI _preferredRaceText;
    [SerializeField] TextMeshProUGUI _preferredBodyTypeText;
    [SerializeField] TextMeshProUGUI _likesText;

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnUpdateNPCData += UpdateNPCData;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnUpdateNPCData -= UpdateNPCData;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnUpdateNPCData -= UpdateNPCData;
    }

    void UpdateNPCData(NPCData pNPCData)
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

        _nameText.text = pNPCData.firstName + " " + pNPCData.lastName;
        _raceText.text = pNPCData.race;
        
        if (pNPCData.gotPreferredRace) _preferredRaceText.text = pNPCData.preferredRace;
        else _preferredRaceText.text = "???";
        
        if (pNPCData.gotPreferredBodyType) _preferredBodyTypeText.text = pNPCData.preferredBodyType;
        else _preferredBodyTypeText.text = "???";
        
        _likesText.text = $"Likes:\n{like1}\n{like2}\n{like3}";
    }
}
