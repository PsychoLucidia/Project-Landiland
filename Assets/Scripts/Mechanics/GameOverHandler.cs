using UnityEngine;

public class GameOverHandler : MonoBehaviour
{
    [SerializeField] CanvasGroup _parentCanvasGroup;

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnGameStateChanged += GameStateChanged;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnGameStateChanged -= GameStateChanged;
    }

    void OnDestroy()
    {
        EventsManager.Instance.gameEvents.OnGameStateChanged -= GameStateChanged;
    }

    public void ShowUI()
    {
        _parentCanvasGroup.alpha = 0;

        _parentCanvasGroup.blocksRaycasts = true;
        _parentCanvasGroup.interactable = true;

        LeanTween.alphaCanvas(_parentCanvasGroup, 1, 0.5f);
    }

    void GameStateChanged(GameState gameState)
    {
        if (gameState == GameState.GameOver)
        {
            ShowUI();
        }
    }
}
