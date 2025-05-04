using TMPro;
using UnityEngine;

public class GuideAnimator : BaseUIAnimator
{
    [Header("Guide Animator")]
    [SerializeField] float _delay = 0f;
    [SerializeField] RectTransform _textRectTransform;

    void Start()
    {
        Close();
    }

    public override void Close()
    {
        canvasGroup.alpha = 0f;
        _textRectTransform.anchoredPosition = (Vector2)originalPositionOnAwake + new Vector2(1920, 0);

        LeanTween.alphaCanvas(canvasGroup, 1, 0.5f).setDelay(_delay);
        LeanTween.alphaCanvas(canvasGroup, 0, 0.5f).setDelay(2f + _delay);

        LeanTween.value(_textRectTransform.gameObject, (Vector3)_textRectTransform.anchoredPosition, originalPositionOnAwake, 0.5f)
            .setOnUpdate((Vector3 val) => { _textRectTransform.anchoredPosition = val; })
            .setEase(LeanTweenType.easeOutCirc)
            .setDelay(_delay)
            .setOnComplete(() => 
            {
                LeanTween.value(_textRectTransform.gameObject, (Vector3)_textRectTransform.anchoredPosition, originalPositionOnAwake + new Vector3(-1920, 0), 0.5f)
                    .setOnUpdate((Vector3 val) => { _textRectTransform.anchoredPosition = val; })
                    .setEase(LeanTweenType.easeInCirc)
                    .setDelay(1.5f);
            });

    }

    public override void Open()
    {
    }
}
