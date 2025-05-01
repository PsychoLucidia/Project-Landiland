using UnityEngine;

[CreateAssetMenu(fileName = "GenderData", menuName = "Scriptable Objects/GenderData")]
public class GenderData : ScriptableObject
{
    public string gender;
    public string[] preferredGender;
}
