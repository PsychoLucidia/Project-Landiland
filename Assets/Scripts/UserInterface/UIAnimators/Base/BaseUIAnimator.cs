using UnityEngine;

public abstract class BaseUIAnimator : MonoBehaviour
{
    [SerializeField] protected CanvasGroup canvasGroup;
    [SerializeField] protected RectTransform rectTransform;
    protected Vector3 originalPositionOnAwake;

    

    public virtual void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        originalPositionOnAwake = rectTransform.anchoredPosition;
    }

    public abstract void Open();
    public abstract void Close();
}
