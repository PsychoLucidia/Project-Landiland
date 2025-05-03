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

    public void BroadcastInputFieldText()
    {
        // Trigger the event for input field text change
        EventsManager.Instance.gameEvents.InputfieldTextChanged(_inputField.text);
    }
}
