using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SpellData))]
public class SpellDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty spellName = serializedObject.FindProperty("spellName");
        SerializedProperty damage = serializedObject.FindProperty("damage");
        SerializedProperty targetCount = serializedObject.FindProperty("targetCount");
        SerializedProperty samePattern = serializedObject.FindProperty("samePatternForAllTargets");
        SerializedProperty sharedPattern = serializedObject.FindProperty("sharedPattern");
        SerializedProperty perTarget = serializedObject.FindProperty("perTargetPatterns");

        EditorGUILayout.PropertyField(spellName, new GUIContent("Nazwa"));
        EditorGUILayout.PropertyField(damage, new GUIContent("Obra¿enia"));

        EditorGUILayout.Space();
        EditorGUILayout.PropertyField(targetCount, new GUIContent("Liczba celów"));
        if (targetCount.intValue < 1)
            targetCount.intValue = 0;

        if (targetCount.intValue > 1)
            EditorGUILayout.PropertyField(samePattern, new GUIContent("Ten sam wzór dla wszystkich"));

        EditorGUILayout.Space();

        if(targetCount.intValue == 1 || samePattern.boolValue)
        {
            EditorGUILayout.PropertyField(sharedPattern, new GUIContent("Wzór"));
        }
        else
        {
            int oldSize = perTarget.arraySize;
            if(oldSize < targetCount.intValue)
            {
                perTarget.arraySize = targetCount.intValue;

                for (int i = oldSize; i < perTarget.arraySize; i++)
                    CopyPattern(sharedPattern, perTarget.GetArrayElementAtIndex(i));
            }

            for(int i = 0; i < targetCount.intValue; i++)
            {
                EditorGUILayout.PropertyField(perTarget.GetArrayElementAtIndex(i), new GUIContent($"Cel {i + 1}"));
                EditorGUILayout.Space(4);
            }
        }

        serializedObject.ApplyModifiedProperties();
    }

    private static void CopyPattern(SerializedProperty from, SerializedProperty to)
    {
        SerializedProperty fromCells = from.FindPropertyRelative("cells");
        SerializedProperty toCells = to.FindPropertyRelative("cells");

        toCells.arraySize = TargetPattern.Size;
        for(int i = 0; i < TargetPattern.Size; i++)
        {
            int value = i < fromCells.arraySize ? fromCells.GetArrayElementAtIndex(i).enumValueIndex : 0;
            toCells.GetArrayElementAtIndex(i).enumValueIndex = value;
        }
    }
}
