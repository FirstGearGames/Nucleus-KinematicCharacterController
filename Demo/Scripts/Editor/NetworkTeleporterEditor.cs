using Nucleus.Integrations.Unity.Editor;
using UnityEditor;
using UnityEngine;

namespace Nucleus.Integrations.Unity.KinematicCharacterController.Demo.Editor
{
    /// <summary>
    /// Draws the inspector for <see cref="NetworkTeleporter"/>: where it sends a character and its zone, with a warning for a zone that
    /// cannot work.
    /// </summary>
    [CustomEditor(typeof(NetworkTeleporter))]
    [CanEditMultipleObjects]
    public class NetworkTeleporterEditor : UnityEditor.Editor
    {
        /// <summary>
        /// The script reference the inspector's first row shows.
        /// </summary>
        private SerializedProperty _scriptSerializedProperty;
        /// <summary>
        /// The zone the teleporter sends a character to.
        /// </summary>
        private SerializedProperty _zoneIdSerializedProperty;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            NucleusInspectorGUI.DrawScriptField(_scriptSerializedProperty);
            NucleusInspectorGUI.DrawPropertiesWithoutScript(serializedObject);

            if (_zoneIdSerializedProperty.intValue == NetworkTeleporter.UnsetZoneId)
                EditorGUILayout.HelpBox("A zone of 0 means no teleporter, so a character standing here is never sent anywhere. Give each teleporter in the scene its own zone from 1 to 255.", MessageType.Warning);
        }

        /// <summary>
        /// Finds each serialized property once, as the inspector opens, rather than on every repaint.
        /// </summary>
        private void OnEnable()
        {
            _scriptSerializedProperty = serializedObject.FindProperty(NucleusInspectorGUI.ScriptPropertyName);
            _zoneIdSerializedProperty = serializedObject.FindProperty("_zoneId");
        }
    }
}
