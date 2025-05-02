using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "RaceData", menuName = "Scriptable Objects/RaceData")]
public class RaceData : ScriptableObject
{
    public string raceName;
    public string[] preferredRace;
    public Image raceImage;

    void OnValidate()
    {
        #if UNITY_EDITOR
        raceName = name;
        UnityEditor.EditorUtility.SetDirty(this);
        #endif        
    }
}