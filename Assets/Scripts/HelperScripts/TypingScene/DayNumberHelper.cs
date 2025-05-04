using TMPro;
using UnityEngine;

public class DayNumberHelper : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _text;

    void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _text.text = GameManager.Instance.currentDay.ToString();        
    }
}
