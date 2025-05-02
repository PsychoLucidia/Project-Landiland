using UnityEngine;

public class LoadingScreenInstance : MonoBehaviour
{
    public static LoadingScreenInstance Instance { get; private set; }

    [SerializeField] ScreenPage _screenPage;

    void Awake()
    {
        SingletonInit();

        _screenPage = GetComponentInChildren<ScreenPage>();
    }

    void SingletonInit()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void OpenLoadingScreen()
    {
        if (_screenPage == null) return;
        _screenPage.OpenPage();
    }

    public void CloseLoadingScreen()
    {
        if (_screenPage == null) return;
        _screenPage.ClosePage();
    }
}
