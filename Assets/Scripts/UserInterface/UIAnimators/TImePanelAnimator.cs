using UnityEngine;

public class TImePanelAnimator : BaseUIAnimator
{
    [SerializeField] float _delay = 0f;

    public override void Close()
    {
        throw new System.NotImplementedException();
    }

    public override void Open()
    {
        rectTransform.localScale = new Vector3(0, 1, 1);

        LeanTween.scale(rectTransform.gameObject, new Vector3(1, 1, 1), 0.5f).setEase(LeanTweenType.easeOutCirc).setDelay(2f + _delay);
    }

    void Start()
    {
        Open();
    }
}
