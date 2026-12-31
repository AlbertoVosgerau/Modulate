using UnityEditor;
using UnityEngine;

namespace DandyDino.Modulate
{
    [CustomEditor(typeof(BaseView), true)]
    public class ModulateBehaviourEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            if (!((BaseView)target).TryGetComponent(out ModulateViewsContainer _))
            {
                EditorGUILayout.HelpBox("Outside a Views Container: its manager still finds it, but it can't be injected.", MessageType.Info);
            }

            DrawDefaultInspector();
        }
    }
}