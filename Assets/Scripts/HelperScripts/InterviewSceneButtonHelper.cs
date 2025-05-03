using UnityEngine;
using UnityEngine.UI;

public class InterviewSceneButtonHelper : MonoBehaviour
{
    [SerializeField] Button _button;

    void Awake()
    {
        _button = GetComponent<Button>();
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnButtonToggle += ButtonToggle;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnButtonToggle -= ButtonToggle;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnButtonToggle -= ButtonToggle;
    }

    public void ProceedMatchmaking()
    {
        EventsManager.Instance.gameEvents.UpdateMatchmakingPart(MatchmakingParts.End);
    }

    void ButtonToggle(bool toggle)
    {
        _button.interactable = toggle;
    }
}
