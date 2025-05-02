using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PageAnimator : MonoBehaviour
{
    [SerializeField] protected BaseUIAnimator[] _animators;
    [SerializeField] protected ParentAnimator _parentAnimatior;

    protected Coroutine openCoroutine;
    protected Coroutine closeCoroutine;

    protected virtual void Awake()
    {
        _animators = GetAnimators();
        _parentAnimatior = GetComponent<ParentAnimator>();
    }

    protected virtual void OnEnable()
    {
        OpenAnimation();
    }

    public virtual void OpenAnimation()
    {
        if (openCoroutine != null)
        {
            StopCoroutine(openCoroutine);
        }
        
        openCoroutine = StartCoroutine(OpenAnimationCoroutine());
    }

    public virtual void CloseAnimation()
    {
        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
        }

        closeCoroutine = StartCoroutine(CloseAnimationCoroutine());
    }

    protected IEnumerator OpenAnimationCoroutine()
    {
        foreach (BaseUIAnimator animator in _animators)
        {
            animator.Open();
        }

        yield return new WaitForSecondsRealtime(_parentAnimatior.OpenAnimationDuration);
        openCoroutine = null;    
    }

    protected IEnumerator CloseAnimationCoroutine()
    {
        foreach (BaseUIAnimator animator in _animators)
        {
            animator.Close();
        }

        yield return new WaitForSecondsRealtime(_parentAnimatior.CloseAnimationDuration);
        closeCoroutine = null;    
        gameObject.SetActive(false);
    }

    BaseUIAnimator[] GetAnimators()
    {
        List<BaseUIAnimator> animators = new List<BaseUIAnimator>();
        
        Transform[] transforms = GetComponentsInChildren<Transform>();
        
        foreach (Transform transform in transforms)
        {
            BaseUIAnimator animator = transform.GetComponent<BaseUIAnimator>();
            if (animator != null)
            {
                animators.Add(animator);
            }
        }

        return animators.ToArray();
    }
}
