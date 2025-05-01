using UnityEngine;

public class ScreenPage : MonoBehaviour
{
    [SerializeField] GameObject _firstSelectedBtn;
    [SerializeField] GameObject _pageRoot;

    public bool exitOnNewPage = true;
    public bool openFromPreviousPage = true;

    public void OpenPage()
    {
        PageAnimator pageAnimator = _pageRoot.GetComponent<PageAnimator>();
    }

    public void ClosePage()
    {

    }
}
