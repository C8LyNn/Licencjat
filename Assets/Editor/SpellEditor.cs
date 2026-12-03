using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SpellSO))]
public class SpellEditor : Editor
{
    public override void OnInspectorGUI()
    {
        SpellSO data = (SpellSO)target;
        base.OnInspectorGUI();
    }
}
