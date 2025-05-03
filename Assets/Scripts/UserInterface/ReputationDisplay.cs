using TMPro;
using UnityEngine;

public class ReputationDisplay : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI reputationText;

    void Update() => UpdateReputation();

    public void UpdateReputation()
    {
        reputationText.text = GameManager.Instance.reputation.ToString();
    }
}
