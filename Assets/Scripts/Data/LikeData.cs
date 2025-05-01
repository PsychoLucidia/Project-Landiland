using UnityEngine;

[CreateAssetMenu(fileName = "LikeData", menuName = "Scriptable Objects/LikeData")]
public class LikeData : ScriptableObject
{
    public string like;
    public string[] otherLikes;

    void OnValidate()
    {
        #if UNITY_EDITOR
        like = name;
        UnityEditor.EditorUtility.SetDirty(this);
        #endif
    }    
}


