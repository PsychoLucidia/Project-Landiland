using UnityEngine;

[CreateAssetMenu(fileName = "GenderData", menuName = "Scriptable Objects/GenderData")]
public class GenderData : ScriptableObject
{
    public string gender;
    public string[] preferredGender;

    void OnValidate()
    {
        #if UNITY_EDITOR
        gender = name;
        UnityEditor.EditorUtility.SetDirty(this);
        #endif
    }
}
