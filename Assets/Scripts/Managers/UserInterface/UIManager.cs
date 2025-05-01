using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    private Stack<ScreenPage> _pageStack = new Stack<ScreenPage>();

    void Awake()
    {
        SingletonInit();
    }

    /// <summary>
    /// Initializes the singleton instance of the UIManager.
    /// Ensures that the UIManager persists across scene loads.
    /// </summary>
    void SingletonInit()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(this);        
    }

    public void OpenPage(ScreenPage page)
    {
        page.OpenPage();

        if (_pageStack.Count > 0)
        {
            ScreenPage topPage = _pageStack.Peek();

            if (topPage.exitOnNewPage)
            {
                topPage.ClosePage();
            }
        }

        _pageStack.Push(page);
    }

    public void ClosePage()
    {
        if (_pageStack.Count > 1)
        {
            ScreenPage topPage = _pageStack.Pop();
            topPage.ClosePage();

            ScreenPage previousPage = _pageStack.Peek();
            if (previousPage.openFromPreviousPage)
            {
                previousPage.OpenPage();
            }
        }
    }
}
