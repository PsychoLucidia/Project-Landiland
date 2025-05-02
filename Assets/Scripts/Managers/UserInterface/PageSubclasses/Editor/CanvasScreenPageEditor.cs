using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CanvasScreenPage))]
public class CanvasScreenPageEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        CanvasScreenPage canvasScreenPage = (CanvasScreenPage)target;

        if (GUILayout.Button("Open Page"))
        {
            canvasScreenPage.OpenPage();
        }

        if (GUILayout.Button("Close Page"))
        {
            canvasScreenPage.ClosePage();
        }
    }
}
