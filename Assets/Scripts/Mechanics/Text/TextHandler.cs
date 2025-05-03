using TMPro;
using UnityEngine;

public class TextHandler : MonoBehaviour
{
    public RectTransform rectTransform;
    [SerializeField] Color32 _colorHighlight;
    [SerializeField] float _fallSpeed = 20f;
    [SerializeField] float _bottomThresholdY = -400f;

    public string TextToMatch;
    public TextMeshProUGUI textMeshPro;
    public NPCData data;

    public void SetFallSpeed(float fallSpeed) => _fallSpeed = fallSpeed;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        textMeshPro = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        // Set the initial text to match
        textMeshPro.text = TextToMatch;
    }

    void Update()
    {
        FallHandler();
    }

    void OnEnable()
    {
        // Subscribe to the event
        EventsManager.Instance.gameEvents.OnInputfieldTextChanged += UpdateTextColor;
    }

    void OnDisable()
    {
        // Unsubscribe from the event to avoid memory leaks
        EventsManager.Instance.gameEvents.OnInputfieldTextChanged -= UpdateTextColor;
    }

    void OnDestroy()
    {
        // Unsubscribe from the event to avoid memory leaks
        EventsManager.Instance.gameEvents.OnInputfieldTextChanged -= UpdateTextColor;
    }

    void UpdateTextColor(string text)
    {
        string thisWord = TextToMatch;

        if (text.Length > thisWord.Length || thisWord.Substring(0, text.Length) != text)
        {
            textMeshPro.text = thisWord; // Reset to original text if not matching
            return;
        }

        string typedText = thisWord.Substring(0, text.Length);
        string remainingText = thisWord.Substring(text.Length);

        textMeshPro.text = $"<color=#{ColorUtility.ToHtmlStringRGB(_colorHighlight)}>{typedText}</color>{remainingText}";

        if (text.Equals(thisWord))
        {
            // Trigger the event for word completion
            EventsManager.Instance.gameEvents.WordCompleted(thisWord);
            EventsManager.Instance.systemEvents.SetRemoveInputFieldText();
            Destroy(gameObject); // Destroy the GameObject after word completion
        }
    }


    void FallHandler()
    {
        if (rectTransform.anchoredPosition.y > _bottomThresholdY)
        {
            rectTransform.anchoredPosition -= new Vector2(0, _fallSpeed * Time.deltaTime);
        }
        else
        {
            EventsManager.Instance.gameEvents.WordMissed(TextToMatch);
            // Handle the case when the word falls below the threshold
            Debug.Log("Word missed: " + TextToMatch);
            Destroy(gameObject); // Destroy the GameObject if it falls below the threshold
        }
    }
}
