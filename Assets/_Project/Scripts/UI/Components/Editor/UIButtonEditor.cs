#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

[CustomEditor(typeof(UIButton))]
public class UIButtonEditor : ButtonEditor
{
    private SerializedProperty buttonTransformProperty;
    private SerializedProperty scaleProperty;

    protected override void OnEnable()
    {
        base.OnEnable();
        buttonTransformProperty = serializedObject.FindProperty("buttonTransform");
        scaleProperty = serializedObject.FindProperty("scale");
    }

    public override void OnInspectorGUI()
    {
        // Draw the default Button inspector first
        base.OnInspectorGUI();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("UIButton Settings", EditorStyles.boldLabel);

        // Update the serialized object
        serializedObject.Update();

        // Draw our custom properties
        EditorGUILayout.PropertyField(buttonTransformProperty);
        EditorGUILayout.PropertyField(scaleProperty);

        // Apply changes to the serialized object
        serializedObject.ApplyModifiedProperties();
    }
}
#endif
