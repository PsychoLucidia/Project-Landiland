using UnityEngine;

public class ScreenPage : MonoBehaviour
{
    [SerializeField] GameObject _firstSelectedBtn;
    [SerializeField] GameObject _pageRoot;

    public bool exitOnNewPage = true;
    public bool openFromPreviousPage = true;

    public void OpenPage()
    {
        _pageRoot.SetActive(true);
        PageAnimator pageAnimator = _pageRoot.GetComponent<PageAnimator>();
        pageAnimator.OpenAnimation();
        

    }

    public void ClosePage()
    {
        
    }
}
