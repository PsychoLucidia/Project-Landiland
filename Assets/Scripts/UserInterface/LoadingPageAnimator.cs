using System.Collections;
using UnityEngine;

public class LoadingPageAnimator : PageAnimator
{
    private Coroutine _openLoadingCoroutine;
    private Coroutine _closeLoadingCoroutine;

    protected override void OnEnable()
    {
        
    }

    public override void OpenAnimation()
    {
        if (_openLoadingCoroutine != null)
        {
            StopCoroutine(_openLoadingCoroutine);
        }

        _openLoadingCoroutine = StartCoroutine(OpenLoadingAnimationCoroutine());
    }

    public override void CloseAnimation()
    {
        if (_closeLoadingCoroutine != null)
        {
            StopCoroutine(_closeLoadingCoroutine);
        }

        _closeLoadingCoroutine = StartCoroutine(CloseLoadingAnimationCoroutine());
    }

    IEnumerator OpenLoadingAnimationCoroutine()
    {
        openCoroutine = StartCoroutine(OpenAnimationCoroutine());

        yield return new WaitUntil(() => openCoroutine == null);
        EventsManager.Instance.systemEvents.SetIsGameLoading(true);
        _openLoadingCoroutine = null;
    }

    IEnumerator CloseLoadingAnimationCoroutine()
    {
        closeCoroutine = StartCoroutine(CloseAnimationCoroutine());
        foreach (BaseUIAnimator animator in _animators)
        {
            animator.Close();
        }
        
        yield return new WaitForSecondsRealtime(_parentAnimatior.CloseAnimationDuration);
        EventsManager.Instance.systemEvents.SetIsGameLoading(false);
        _closeLoadingCoroutine = null;
        closeCoroutine = null;
        gameObject.SetActive(false);
    }
}
