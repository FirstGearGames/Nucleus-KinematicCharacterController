using Nucleus.Integrations.Unity.Editor;
using UnityEditor;
using UnityEngine;

namespace Nucleus.Integrations.Unity.KinematicCharacterController.Demo.Editor
{
    /// <summary>
    /// Draws the inspector for <see cref="NetworkPathMover"/>: the path and how fast it is travelled, the turn rate, and while playing, the
    /// mover's clock.
    /// </summary>
    [CustomEditor(typeof(NetworkPathMover))]
    [CanEditMultipleObjects]
    public class NetworkPathMoverEditor : UnityEditor.Editor
    {
        /// <summary>
        /// The script reference the inspector's first row shows.
        /// </summary>
        private SerializedProperty _scriptSerializedProperty;
        /// <summary>
        /// The waypoints the mover travels between.
        /// </summary>
        private SerializedProperty _waypointsSerializedProperty;
        /// <summary>
        /// The speed the mover travels the path at.
        /// </summary>
        private SerializedProperty _speedSerializedProperty;
        /// <summary>
        /// Whether the mover loops back to its first waypoint instead of stopping at its last.
        /// </summary>
        private SerializedProperty _loopEnabledSerializedProperty;
        /// <summary>
        /// How fast the mover turns to face its direction of travel.
        /// </summary>
        private SerializedProperty _turnSpeedSerializedProperty;

        /// <inheritdoc/>
        /// <remarks>The clock advances every tick, so the readout redraws itself while playing.</remarks>
        public override bool RequiresConstantRepaint() => Application.isPlaying;

        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            NucleusInspectorGUI.DrawScriptField(_scriptSerializedProperty);

            serializedObject.Update();

            EditorGUILayout.LabelField("Path", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_waypointsSerializedProperty);
            EditorGUILayout.PropertyField(_speedSerializedProperty);
            EditorGUILayout.PropertyField(_loopEnabledSerializedProperty);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Turning", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_turnSpeedSerializedProperty);

            serializedObject.ApplyModifiedProperties();

            if (!Application.isPlaying)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Live", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Simulated Seconds", $"{((NetworkPathMover)target).GetComponent<ValidatedPhysicsMover>().SimulatedSeconds:F2} s");
        }

        /// <summary>
        /// Finds each serialized property once, as the inspector opens, rather than on every repaint.
        /// </summary>
        private void OnEnable()
        {
            _scriptSerializedProperty = serializedObject.FindProperty(NucleusInspectorGUI.ScriptPropertyName);
            _waypointsSerializedProperty = serializedObject.FindProperty("_waypoints");
            _speedSerializedProperty = serializedObject.FindProperty("_speed");
            _loopEnabledSerializedProperty = serializedObject.FindProperty("_loopEnabled");
            _turnSpeedSerializedProperty = serializedObject.FindProperty("_turnSpeed");
        }
    }
}
