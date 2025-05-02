using UnityEngine;

public class CanvasScreenPage : ScreenPage
{
    public override void OpenPage()
    {
        pageRoot.SetActive(true);
        PageAnimator pageAnimator = pageRoot.GetComponent<PageAnimator>();
        pageAnimator.OpenAnimation();
    }

    public override void ClosePage()
    {
        PageAnimator pageAnimator = pageRoot.GetComponent<PageAnimator>();
        pageAnimator.CloseAnimation();
    }
}
