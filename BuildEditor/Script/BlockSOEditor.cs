using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Blocks), true)]
public class BuildingDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawPropertiesExcluding(
            serializedObject,
            "m_Script",
            nameof(Blocks.useAutoTile),
            nameof(Blocks.sprites),
            nameof(Blocks.sprite),
            nameof(Blocks.cells)
        );
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Block Settings", EditorStyles.boldLabel);
        SerializedProperty useAutoTile = serializedObject.FindProperty(nameof(Blocks.useAutoTile));
        SerializedProperty sprites = serializedObject.FindProperty(nameof(Blocks.sprites));
        SerializedProperty sprite = serializedObject.FindProperty(nameof(Blocks.sprite));
        if (useAutoTile != null)
        {
            EditorGUILayout.PropertyField(useAutoTile);
            if (useAutoTile.boolValue)
            {
                if (sprites != null)
                {
                    if (sprites.arraySize != 16) sprites.arraySize = 16;
                    EditorGUILayout.PropertyField(sprites, new GUIContent("AutoTile Sprites (16)"), true);
                }
            }
            else if (sprite != null)
            {
                EditorGUILayout.PropertyField(sprite);
            }
        }
        SerializedProperty cells = serializedObject.FindProperty(nameof(Blocks.cells));
        if (cells == null)
        {
            serializedObject.ApplyModifiedProperties();
            return;
        }
        if (cells.arraySize != 9) cells.arraySize = 9;

        EditorGUILayout.Space();
        bool hasCell = false;
        for (int y = 2; y >= 0; y--)
        {
            EditorGUILayout.BeginHorizontal();
            for (int x = 0; x < 3; x++)
            {
                SerializedProperty cell = cells.GetArrayElementAtIndex(y * 3 + x);
                cell.boolValue = GUILayout.Toggle(
                    cell.boolValue, "", "Button",
                    GUILayout.Width(40), GUILayout.Height(40));
                hasCell |= cell.boolValue;
            }
            EditorGUILayout.EndHorizontal();
        }
        if (!hasCell)
            EditorGUILayout.HelpBox("Select at least one cell.", MessageType.Warning);
        serializedObject.ApplyModifiedProperties();
    }
}
