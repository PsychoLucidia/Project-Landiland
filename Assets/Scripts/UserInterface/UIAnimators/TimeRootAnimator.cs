using UnityEngine;

public class TimeRootAnimator : BaseUIAnimator
{
    protected override void Awake()
    {
        base.Awake();
    }

    void Start()
    {
        Open();
    }

    public override void Open()
    {
        rectTransform.anchoredPosition = originalPositionOnAwake + new Vector3(50, 0, 0);
        canvasGroup.alpha = 0f;

        LeanTween.value(gameObject, (Vector3)rectTransform.anchoredPosition, originalPositionOnAwake, 2f)
            .setEase(LeanTweenType.easeOutCubic)
            .setOnUpdate((Vector3 val) => { rectTransform.anchoredPosition = val; });
        LeanTween.alphaCanvas(canvasGroup, 1f, 2f).setEase(LeanTweenType.easeOutCubic);
    }

    public override void Close()
    {
        throw new System.NotImplementedException();
    }
}
