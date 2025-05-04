using UnityEngine;

public class TypingIntroAnimator : BaseUIAnimator
{
    [SerializeField] CanvasGroup _bgCanvasGroup;
    [SerializeField] CanvasGroup _textCanvasGroup;

    void Start()
    {
        Close();
    }

    public override void Close()
    {
        _textCanvasGroup.alpha = 0f;
        _bgCanvasGroup.alpha = 1f;

        LeanTween.alphaCanvas(_bgCanvasGroup, 0f, 0.5f).setDelay(2f);
        LeanTween.alphaCanvas(_textCanvasGroup, 1f, 0.5f).setOnComplete(() => 
        {
            LeanTween.alphaCanvas(_textCanvasGroup, 0f, 0.5f).setDelay(1.5f);
        });
    }

    public override void Open()
    {
        throw new System.NotImplementedException();
    }
}
