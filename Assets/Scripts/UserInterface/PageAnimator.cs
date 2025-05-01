using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PageAnimator : MonoBehaviour
{
    [SerializeField] BaseUIAnimator[] _animators;
    [SerializeField] ParentAnimator _parentAnimatior;

    void Awake()
    {
        _animators = GetAnimators();
        _parentAnimatior = GetComponent<ParentAnimator>();
        
    }

    void OnEnable()
    {
        OpenAnimation();
    }

    public void OpenAnimation()
    {
        foreach (BaseUIAnimator animator in _animators)
        {
            animator.Open();
        }
    }

    public void CloseAnimation()
    {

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

    IEnumerator CloseAnimationCoroutine()
    {
        foreach (BaseUIAnimator animator in _animators)
        {
            animator.Close();
        }
        yield return new WaitForSecondsRealtime(_parentAnimatior.CloseAnimationDuration);
    }
}
