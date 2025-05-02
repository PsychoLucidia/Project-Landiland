using UnityEngine;

public class ScreenPage : MonoBehaviour
{
    [SerializeField] protected GameObject _firstSelectedBtn;
    [SerializeField] protected GameObject pageRoot;

    public bool exitOnNewPage = true;
    public bool openFromPreviousPage = true;

    public virtual void OpenPage()
    {
        pageRoot.SetActive(true);
        PageAnimator pageAnimator = pageRoot.GetComponent<PageAnimator>();
        pageAnimator.OpenAnimation();
        

    }

    public virtual void ClosePage()
    {
        PageAnimator pageAnimator = pageRoot.GetComponent<PageAnimator>();
        pageAnimator.CloseAnimation();   
    }
}
