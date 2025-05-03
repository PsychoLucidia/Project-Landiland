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
        _parentAnimatior = GetComponent<ParentAnimator>();
        _animators = GetAnimators();
    }

    protected virtual void OnEnable()
    {
        
    }

    public virtual void OpenAnimation()
    {
        if (openCoroutine != null)
        {
            StopCoroutine(openCoroutine);
        }
        
        Debug.LogWarning("PageAnimator (" + gameObject.name + "): Open Animation");

        openCoroutine = StartCoroutine(OpenAnimationCoroutine());
    }

    public virtual void CloseAnimation()
    {
        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
        }

        Debug.LogWarning("PageAnimator (" + gameObject.name + "): Open Animation");

        closeCoroutine = StartCoroutine(CloseAnimationCoroutine());
    }

    protected IEnumerator OpenAnimationCoroutine()
    {
        _parentAnimatior.Open();
        foreach (BaseUIAnimator animator in _animators)
        {
            animator.Open();
        }

        yield return new WaitForSecondsRealtime(_parentAnimatior.OpenAnimationDuration);
        openCoroutine = null;    
    }

    protected IEnumerator CloseAnimationCoroutine()
    {
        _parentAnimatior.Close();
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
        
        animators.AddRange(GetComponentsInChildren<BaseUIAnimator>(true));

        foreach (BaseUIAnimator animator in animators)
        {
            if (animator == _parentAnimatior)
            {
                animators.Remove(animator);
                break;
            }
        }

        return animators.ToArray();
    }
}
