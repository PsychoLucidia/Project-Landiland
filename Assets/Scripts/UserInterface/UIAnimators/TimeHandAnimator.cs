using UnityEngine;

public class TimeHandAnimator : BaseUIAnimator
{
    [SerializeField] float rotationValue;
    [SerializeField] float _delay = 0f;

    public override void Close()
    {
        throw new System.NotImplementedException();
    }

    public override void Open()
    {
        rectTransform.localRotation = Quaternion.Euler(0, 0, -125);

        LeanTween.rotateZ(rectTransform.gameObject, rotationValue, 0.5f).setEase(LeanTweenType.easeOutBounce).setDelay(1f + _delay);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Open();
    }
}
