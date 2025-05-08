using UnityEngine;
using TMPro;

public class InputFieldTypeHandler : MonoBehaviour
{
    [SerializeField] NPCData _NPCData;
    [SerializeField] TMP_InputField _inputField;

    void Awake()
    {
        _inputField = GetComponent<TMP_InputField>();
    }

    void OnEnable()
    {
        EventsManager.Instance.systemEvents.RemoveInputFieldText += RemoveInputFieldText;
    }

    void OnDisable()
    {
        EventsManager.Instance.systemEvents.RemoveInputFieldText -= RemoveInputFieldText;
    }

    void OnDestroy()
    {
        EventsManager.Instance.systemEvents.RemoveInputFieldText -= RemoveInputFieldText;
    }

    /// <summary>
    /// Broadcasts the input field's text to either the RemoveInputFieldText
    /// or InputfieldTextChanged event.
    /// </summary>
    /// <remarks>
    /// If the input field is empty or contains only a space, the RemoveInputFieldText event is triggered.
    /// Otherwise, the InputfieldTextChanged event is triggered with the input field's text as the argument.
    /// </remarks>
    public void BroadcastInputFieldText()
    {
        if (_inputField.Equals(" "))
        {
            RemoveInputFieldText();
        }
        else
        {
            EventsManager.Instance.gameEvents.InputfieldTextChanged(_inputField.text);
        }
    }

    void RemoveInputFieldText()
    {
        _inputField.text = string.Empty;
    }
}
