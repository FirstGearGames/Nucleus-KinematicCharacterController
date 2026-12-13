using Nucleus.Integrations.Unity.Editor;
using UnityEditor;
using UnityEngine;

namespace Nucleus.Integrations.Unity.KinematicCharacterController.Demo.Editor
{
    /// <summary>
    /// Draws the inspector for <see cref="DemoOrbitCamera"/>: the distance, zoom range, look sensitivity, pitch limits and obstruction radius.
    /// </summary>
    [CustomEditor(typeof(DemoOrbitCamera))]
    public class DemoOrbitCameraEditor : UnityEditor.Editor
    {
        /// <summary>
        /// The script reference the inspector's first row shows.
        /// </summary>
        private SerializedProperty _scriptSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            NucleusInspectorGUI.DrawScriptField(_scriptSerializedProperty);
            NucleusInspectorGUI.DrawPropertiesWithoutScript(serializedObject);
        }

        /// <summary>
        /// Finds each serialized property once, as the inspector opens, rather than on every repaint.
        /// </summary>
        private void OnEnable() => _scriptSerializedProperty = serializedObject.FindProperty(NucleusInspectorGUI.ScriptPropertyName);
    }
}
