using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "RaceData", menuName = "Scriptable Objects/RaceData")]
public class RaceData : ScriptableObject
{
    public string raceName;

    public string[] firstName;
    public string[] lastName;

    public string[] bodyType;

    public Image raceImageMale;
    public Image raceImageFemale;

    void OnValidate()
    {
        #if UNITY_EDITOR
        raceName = name;
        UnityEditor.EditorUtility.SetDirty(this); 
        #endif        
    }
}