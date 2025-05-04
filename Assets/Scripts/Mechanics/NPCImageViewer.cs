using UnityEngine;
using UnityEngine.UI;

public class NPCImageViewer : BaseUIAnimator
{
    private Image _displayImage; 

    [SerializeField] float _openAndCloseTime = 0.5f;
    [SerializeField] LeanTweenType _openEaseType = LeanTweenType.linear;
    [SerializeField] LeanTweenType _closeEaseType = LeanTweenType.linear;

    protected override void Awake()
    {
        base.Awake();
        _displayImage = GetComponent<Image>();
    }

    void OnEnable()
    {
        var EM = EventsManager.Instance;
        EM.gameEvents.OnUpdateNPCData += UpdateNPCData;
        EM.gameEvents.OnUpdateInterviewPart += OnUpdateInterviewPart;
    }

    void OnDisable()
    {
        var EM = EventsManager.Instance;
        EM.gameEvents.OnUpdateNPCData -= UpdateNPCData;
        EM.gameEvents.OnUpdateInterviewPart -= OnUpdateInterviewPart;
    }

    void OnDestroy()
    {
        var EM = EventsManager.Instance;
        EM.gameEvents.OnUpdateNPCData -= UpdateNPCData;
        EM.gameEvents.OnUpdateInterviewPart -= OnUpdateInterviewPart;
    }

    void UpdateNPCData(NPCData npcData)
    {
        switch (npcData.preferredBodyType)
        {
            case "Masculine":
                if (npcData.imageMale != null)
                {
                    _displayImage.sprite = npcData.imageFemale;
                    _displayImage.color = new Color32 (255, 255, 255, 255);
                }
                else
                {
                    _displayImage.color = new Color32 (255, 255, 255, 0);
                }
                break;
            case "Feminine":
                if (npcData.imageFemale != null)
                {
                    _displayImage.sprite = npcData.imageMale;
                    _displayImage.color = new Color32 (255, 255, 255, 255);
                }
                else
                {
                    _displayImage.color = new Color32 (255, 255, 255, 0);
                }
                break;
            case "Androgynous":
                if (npcData.imageOther != null)
                {
                    _displayImage.sprite = npcData.imageOther;
                    _displayImage.color = new Color32 (255, 255, 255, 255);
                }
                else
                {
                    _displayImage.color = new Color32 (255, 255, 255, 0);
                }
                break;
        }
    }

    void OnUpdateInterviewPart(InterviewParts part)
    {
        switch (part)
        {
            case InterviewParts.Prepare or InterviewParts.Start:
                Open();
                break;
            case InterviewParts.End:
                Close();
                break;
        }
    }

    public override void Open()
    {
        LeanTween.cancel(rectTransform.gameObject);
        canvasGroup.alpha = 0f;
        rectTransform.anchoredPosition = originalPositionOnAwake + new Vector3(-50, 0, 0);

        LeanTween.alphaCanvas(canvasGroup, 1f, _openAndCloseTime).setEase(_openEaseType);
        LeanTween.value(rectTransform.gameObject, (Vector3)rectTransform.anchoredPosition, originalPositionOnAwake, _openAndCloseTime)
            .setEase(_openEaseType)
            .setOnUpdate((Vector3 val) => { rectTransform.anchoredPosition = val; });
    }

    public override void Close()
    {
        LeanTween.cancel(rectTransform.gameObject);

        LeanTween.alphaCanvas(canvasGroup, 0f, _openAndCloseTime).setEase(_closeEaseType);
        LeanTween.value(rectTransform.gameObject, (Vector3)rectTransform.anchoredPosition, originalPositionOnAwake + new Vector3(50, 0, 0), _openAndCloseTime)
            .setEase(_closeEaseType)
            .setOnUpdate((Vector3 val) => { rectTransform.anchoredPosition = val; });
    }
}
