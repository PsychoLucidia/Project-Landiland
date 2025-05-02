using UnityEngine;

public class CanvasScreenPage : ScreenPage
{
    [ContextMenu("Open Page")]
    public override void OpenPage()
    {
        pageRoot.SetActive(true);
        PageAnimator pageAnimator = pageRoot.GetComponent<PageAnimator>();
        pageAnimator.OpenAnimation();
    }

    [ContextMenu("Close Page")]
    public override void ClosePage()
    {
        PageAnimator pageAnimator = pageRoot.GetComponent<PageAnimator>();
        pageAnimator.CloseAnimation();
    }
}
