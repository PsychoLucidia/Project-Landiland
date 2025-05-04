using System.Collections;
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

    private bool _isAnimating = false; // To prevent updates during animation

    public void SetFallSpeed(float fallSpeed) => _fallSpeed = fallSpeed;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        textMeshPro = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        textMeshPro.text = TextToMatch;
    }

    void Update()
    {
        if (!_isAnimating)
        {
            FallHandler();
        }
    }

    void OnEnable()
    {
        EventsManager.Instance.gameEvents.OnInputfieldTextChanged += UpdateTextColor;
    }

    void OnDisable()
    {
        EventsManager.Instance.gameEvents.OnInputfieldTextChanged -= UpdateTextColor;
    }

    void OnDestroy()
    {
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
            EventsManager.Instance.gameEvents.WordCompleted(thisWord);
            EventsManager.Instance.systemEvents.SetRemoveInputFieldText();

            // Start the closing textwriter effect
            StartCoroutine(ClosingTextEffect());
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
            Debug.Log("Word missed: " + TextToMatch);
            Destroy(gameObject);
        }
    }

    private IEnumerator ClosingTextEffect()
    {
        _isAnimating = true; // Prevent updates during animation

        float duration = 0.5f; // Animation duration in seconds
        float elapsedTime = 0f;

        Vector3 originalScale = rectTransform.localScale;
        Color originalColor = textMeshPro.color;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            // Scale down
            float scale = Mathf.Lerp(1f, 3f, elapsedTime / duration);
            rectTransform.localScale = originalScale * scale;

            // Fade out
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / duration);
            textMeshPro.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;
        }

        // Ensure the text is fully invisible and scaled down
        rectTransform.localScale = Vector3.zero;
        textMeshPro.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);

        Destroy(gameObject); // Destroy the GameObject after the animation
    }
}