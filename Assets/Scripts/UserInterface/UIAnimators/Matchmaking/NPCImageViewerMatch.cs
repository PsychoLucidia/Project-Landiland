using UnityEngine;
using UnityEngine.UI;

public class NPCImageViewerMatch : BaseUIAnimator
{


    [SerializeField] NPCViewerMatch _npcViewerMatch;
    [SerializeField] Image _image;

    protected override void Awake()
    {
        _image = GetComponent<Image>();
        _npcViewerMatch = GetComponentInParent<NPCViewerMatch>();
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    void OnEnable()
    {
        _npcViewerMatch.OnImageChanged += OnImageChanged;
    }

    void OnDisable()
    {
        _npcViewerMatch.OnImageChanged -= OnImageChanged;
    }

    void OnDestroy()
    {
        _npcViewerMatch.OnImageChanged -= OnImageChanged;
    }

    void OnImageChanged(Sprite pSprite)
    {
        _image.sprite = pSprite;

        Open();
    }

    public override void Open()
    {
        LeanTween.cancel(gameObject);

        canvasGroup.alpha = 0f;
        rectTransform.anchoredPosition = originalPositionOnAwake + new Vector3(0, -50, 0);

        LeanTween.alphaCanvas(canvasGroup, 1f, 0.5f).setEase(LeanTweenType.easeOutCubic);
        LeanTween.value(gameObject, (Vector3)rectTransform.anchoredPosition, originalPositionOnAwake, 0.5f)
            .setOnUpdate((Vector3 val) => { rectTransform.anchoredPosition = val; })
            .setEase(LeanTweenType.easeOutCubic);
    }

    public override void Close()
    {
        throw new System.NotImplementedException();
    }
}
