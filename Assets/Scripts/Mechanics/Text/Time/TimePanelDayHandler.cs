using TMPro;
using UnityEngine;

public class TimePanelDayHandler : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _dayText;

    void Awake()
    {
        if (_dayText == null) { _dayText = GetComponent<TextMeshProUGUI>(); }
        if (GameManager.Instance == null)
        {
            Debug.LogError($"TimePanelDayHandler ({gameObject.name}): GameManager instance is null.");
        }
    }

    void Start()
    {
        _dayText.text = $"Day {GameManager.Instance.currentDay}";
    }
}
