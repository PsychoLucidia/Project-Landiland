using Unity.VisualScripting;
using UnityEngine;

public class MatchmakingScrollsAnimator : BaseUIAnimator
{
    [SerializeField] float _openAnimationDuration = 0.5f;
    [SerializeField] LeanTweenType _openAnimationType;
    [SerializeField] float _closeAnimationDuration = 0.5f;
    [SerializeField] LeanTweenType _closeAnimationType;

    protected override void Awake()
    {
        base.Awake();
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnUpdateMatchmakingPart += OnMatchmakingPartChanged;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnUpdateMatchmakingPart -= OnMatchmakingPartChanged;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnUpdateMatchmakingPart -= OnMatchmakingPartChanged;
    }

    public override void Open()
    {
        LeanTween.cancel(canvasGroup.gameObject);

        canvasGroup.alpha = 0f;
        rectTransform.localPosition = originalPositionOnAwake + new Vector3(0, -40, 0);

        LeanTween.alphaCanvas(canvasGroup, 1f, _openAnimationDuration).setEase(_openAnimationType);
        LeanTween.moveLocalY(rectTransform.gameObject, originalPositionOnAwake.y, _openAnimationDuration).setEase(_openAnimationType);
    }

    public override void Close()
    {
        LeanTween.cancel(canvasGroup.gameObject);

        LeanTween.alphaCanvas(canvasGroup, 0f, _closeAnimationDuration).setEase(_closeAnimationType);
        LeanTween.moveLocalY(rectTransform.gameObject, originalPositionOnAwake.y - 40, _closeAnimationDuration).setEase(_closeAnimationType);
    }

    void OnMatchmakingPartChanged(MatchmakingParts part)
    {
        switch (part)
        {
            case MatchmakingParts.Prepare:
                break;
            case MatchmakingParts.Start:
                Open();
                break;
            case MatchmakingParts.Select:
                break;
            case MatchmakingParts.End:
                Close();
                break;
        }
    }
}
