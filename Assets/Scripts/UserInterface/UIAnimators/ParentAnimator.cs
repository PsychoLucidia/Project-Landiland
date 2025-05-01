using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ParentAnimator : BaseUIAnimator
{
    [SerializeField] float _openAnimationDuration = 0.3f;
    [SerializeField] float _closeAnimationDuration = 0.3f;

    public override void Open()
    {
        throw new System.NotImplementedException();
    }

    public override void Close()
    {
        throw new System.NotImplementedException();
    }

    public float OpenAnimationDuration => _openAnimationDuration;
    public float CloseAnimationDuration => _closeAnimationDuration;
}
 