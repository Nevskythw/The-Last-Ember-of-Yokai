using UnityEditor;

[CustomEditor(typeof(AkariMovement))]
public class AkariMovementEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (!EditorApplication.isPlaying)
            return;

        var movement = (AkariMovement)target;

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.EnumPopup("Current State", movement.CurrentState);
        }
    }
}
