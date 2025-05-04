using TMPro;
using UnityEngine;

public class DisplayLongestDay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _text;

    void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

    void GameStateChanged(GameState gameState)
    {
        if (gameState == GameState.GameOver)
        {
            _text.text = $"Longest Day: {GameManager.Instance.currentDay}";
        }
    }
}
