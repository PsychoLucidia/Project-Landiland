using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ParentAnimator : BaseUIAnimator
{

    [SerializeField] float _openAnimationDuration = 0.3f;
    [SerializeField] float _closeAnimationDuration = 0.3f;

    [SerializeField] LeanTweenType _openAnimationType;
    [SerializeField] LeanTweenType _closeAnimationType;

    public override void Open()
    {
        LeanTween.cancel(canvasGroup.gameObject);
        canvasGroup.alpha = 0f;

        LeanTween.alphaCanvas(canvasGroup, 1f, _openAnimationDuration).setOnComplete(() =>
        {
            canvasGroup.blocksRaycasts = true;
        })
        .setEase(_openAnimationType);
    }

    public override void Close()
    {
        LeanTween.cancel(canvasGroup.gameObject);
        canvasGroup.blocksRaycasts = false;

        LeanTween.alphaCanvas(canvasGroup, 0f, _closeAnimationDuration).setEase(_closeAnimationType);
    }

    public float OpenAnimationDuration => _openAnimationDuration;
    public float CloseAnimationDuration => _closeAnimationDuration;
}
 