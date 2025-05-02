using UnityEngine;

[CreateAssetMenu(fileName = "SexualityData", menuName = "Scriptable Objects/SexualityData")]
public class SexualityData : ScriptableObject
{
    public string sexualityName;
    public string[] preferredSexuality;

    void OnValidate()
    {
        #if UNITY_EDITOR
        sexualityName = name;
        UnityEditor.EditorUtility.SetDirty(this);
        #endif        
    }
}
