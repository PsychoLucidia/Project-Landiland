using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PartnerPanelAnimator : BaseUIAnimator
{
    [SerializeField] Image _image1;
    [SerializeField] Image _image2;
    [SerializeField] TextMeshProUGUI _name1Text;
    [SerializeField] TextMeshProUGUI _name2Text;

    protected override void Awake()
    {
        base.Awake();
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnSendDateComparison += OnSendData;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnSendDateComparison -= OnSendData;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnSendDateComparison -= OnSendData;
    }

    void OnSendData(NPCData npc1, NPCData npc2)
    {
        Close();
        DisplayDataOne(npc1);
        DisplayDataTwo(npc2);
    }

    void DisplayDataOne(NPCData npcData)
    {
        if (npcData.preferredBodyType.Equals("Masculine"))
        {
            _image1.sprite = npcData.imageFemale;
            _name1Text.text = npcData.firstName + " " + npcData.lastName;
        }
        else if (npcData.preferredBodyType.Equals("Feminine"))
        {
            _image1.sprite = npcData.imageMale;
            _name1Text.text = npcData.firstName + " " + npcData.lastName;
        }
        else if (npcData.preferredBodyType.Equals("Androgynous"))
        {
            _image1.sprite = npcData.imageOther;
            _name1Text.text = npcData.firstName + " " + npcData.lastName;
        }
    }

    void DisplayDataTwo(NPCData npcData)
    {
        if (npcData.preferredBodyType.Equals("Masculine"))
        {
            _image2.sprite = npcData.imageFemale;
            _name2Text.text = npcData.firstName + " " + npcData.lastName;
        }
        else if (npcData.preferredBodyType.Equals("Feminine"))
        {
            _image2.sprite = npcData.imageMale;
            _name2Text.text = npcData.firstName + " " + npcData.lastName;
        }
        else if (npcData.preferredBodyType.Equals("Androgynous"))
        {
            _image2.sprite = npcData.imageOther;
            _name2Text.text = npcData.firstName + " " + npcData.lastName;
        }
    }

    public override void Close()
    {
        canvasGroup.alpha = 0f;
        rectTransform.localScale = Vector3.one * 1.2f;

        LeanTween.scale(rectTransform.gameObject, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutCirc);
        LeanTween.alphaCanvas(canvasGroup, 1, 0.5f).setOnComplete(() => {
            LeanTween.alphaCanvas(canvasGroup, 0, 0.5f).setDelay(1f);
            LeanTween.scale(rectTransform.gameObject, Vector3.one * 0.8f, 0.5f).setEase(LeanTweenType.easeInCirc).setDelay(1f);
        });
    }

    public override void Open()
    {
        throw new System.NotImplementedException();
    }
}
