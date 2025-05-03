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

    public void BroadcastInputFieldText()
    {
        // Trigger the event for input field text change
        EventsManager.Instance.gameEvents.InputfieldTextChanged(_inputField.text);
    }

    void RemoveInputFieldText()
    {
        _inputField.text = string.Empty;
    }
}
