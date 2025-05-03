using UnityEngine;

[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public abstract class BaseUIAnimator : MonoBehaviour
{
    [SerializeField] protected CanvasGroup canvasGroup;
    [SerializeField] protected RectTransform rectTransform;
    [SerializeField] protected Vector3 originalPositionOnAwake;

    protected virtual void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        originalPositionOnAwake = rectTransform.anchoredPosition;
    }

    public abstract void Open();
    public abstract void Close();
}
