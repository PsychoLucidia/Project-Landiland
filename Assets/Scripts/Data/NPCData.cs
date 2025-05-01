using UnityEngine;

[CreateAssetMenu(fileName = "NPCData", menuName = "Scriptable Objects/NPCData")]
public class NPCData : ScriptableObject
{
    public PrefenceData preferences; 
}

[System.Serializable]
public class PrefenceData
{
    public string[] prefences;
    public string[] fallbackPreferences;
}
