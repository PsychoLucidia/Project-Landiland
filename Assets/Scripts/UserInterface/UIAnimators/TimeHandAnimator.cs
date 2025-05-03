using UnityEngine;

public class TimeHandAnimator : BaseUIAnimator
{
    [SerializeField] float rotationValue;

    public override void Close()
    {
        throw new System.NotImplementedException();
    }

    public override void Open()
    {
        rectTransform.localRotation = Quaternion.Euler(0, 0, -125);

        LeanTween.rotateZ(rectTransform.gameObject, rotationValue, 0.5f).setEase(LeanTweenType.easeOutBounce).setDelay(1f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Open();
    }
}
