using TMPro;
using UnityEngine;

public class ReputationDisplay : MonoBehaviour
{
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] TextMeshProUGUI reputationText;

    void Update()
    {
        UpdateReputation();
    }

    public void UpdateReputation()
    {
        reputationText.text = $"Reputation: {GameManager.Instance.reputation}";
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnShowReputationText += ShowUI;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnShowReputationText -= ShowUI;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnShowReputationText -= ShowUI;
    }

    void ShowUI(bool show)
    {
        if (show)
        {
            canvasGroup.alpha = 0;
            LeanTween.alphaCanvas(canvasGroup, 1, 0.5f);
        }
        else
        {
            LeanTween.alphaCanvas(canvasGroup, 0, 0.5f);
        }
    }
}
