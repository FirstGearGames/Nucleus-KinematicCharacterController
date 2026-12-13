using Nucleus.Integrations.Unity.Editor;
using UnityEditor;
using UnityEngine;

namespace Nucleus.Integrations.Unity.KinematicCharacterController.Demo.Editor
{
    /// <summary>
    /// Draws the inspector for <see cref="NetworkDemoHud"/>: the address its client connects to.
    /// </summary>
    [CustomEditor(typeof(NetworkDemoHud))]
    public class NetworkDemoHudEditor : UnityEditor.Editor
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
