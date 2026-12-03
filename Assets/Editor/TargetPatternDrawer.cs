using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using Codice.Client.Common.GameUI;

[CustomPropertyDrawer(typeof(TargetPattern))]
public class TargetPatternDrawer : PropertyDrawer
{
    private const float CellSize = 32f;
    private const float Spacing = 4f;
    private const float HelpBoxHeight = 38f;

    private static readonly Color[] StateColors =
    {
        new Color(0.55f, 0.55f, 0.55f),
        new Color(0.20f, 0.20f, 0.20f),
        new Color(1.00f, 1.00f, 1.00f),
        new Color(0.10f, 0.90f, 0.90f),
    };

    private static readonly string[] ShortNames = { "", "C", "S", "M" };

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUIUtility.singleLineHeight + Spacing;
        height += CellSize + Spacing;
        height += GetWarnings(property).Count * (HelpBoxHeight + Spacing);
        return height;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty cells = property.FindPropertyRelative("cells");
        if (cells.arraySize != TargetPattern.Size)
            cells.arraySize = TargetPattern.Size;

        Rect labelRect = new Rect(position.x, position.y, position.width,
            EditorGUIUtility.singleLineHeight);
        EditorGUI.LabelField(labelRect, label);

        float y = labelRect.yMax + Spacing;
        Color oldColor = GUI.backgroundColor;

        for (int i = 0; i < TargetPattern.Size; i++)
        {
            SerializedProperty cell = cells.GetArrayElementAtIndex(i);
            int state = cell.enumValueIndex;

            Rect cellRect = new Rect(position.x + i * (CellSize + Spacing), y, CellSize, CellSize);
            GUI.backgroundColor = StateColors[state];

            GUIContent content = new GUIContent(ShortNames[state], cell.enumDisplayNames[state]);

            if (GUI.Button(cellRect, content))
            {
                cell.enumValueIndex = (state + 1) % StateColors.Length;
            }
        }

        GUI.backgroundColor = oldColor;
        y += CellSize + Spacing;

        foreach (string warning in GetWarnings(property))
        {
            Rect boxRect = new Rect(position.x, y, position.width, HelpBoxHeight);
            EditorGUI.HelpBox(boxRect, warning, MessageType.Warning);
            y += HelpBoxHeight + Spacing;
        }

        EditorGUI.EndProperty();
    }

        private static List<string> GetWarnings(SerializedProperty property)
    {
        SerializedProperty cells = property.FindPropertyRelative("cells");
        TargetCell[] values = new TargetCell[cells.arraySize];

        for (int i = 0; i < cells.arraySize; i++)
            values[i] = (TargetCell)cells.GetArrayElementAtIndex(i).enumValueIndex;

        return TargetPattern.Validate(values);
    }
}
