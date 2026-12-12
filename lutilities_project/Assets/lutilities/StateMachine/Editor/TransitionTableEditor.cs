using lutilities.StateMachine.ScriptableObjects;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace lutilities.StateMachine
{
    [CustomEditor(typeof(TransitionTableSO))]
    public class TransitionTableEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            var field = new PropertyField(serializedObject.FindProperty("_transitions")); // nome do seu array
            root.Add(field);

            field.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                var lv = field.Q<ListView>();
                if (lv == null) return;
                lv.style.maxHeight = StyleKeyword.None;
                var scroll = lv.Q<ScrollView>();
                if (scroll != null)
                    scroll.style.maxHeight = StyleKeyword.None;
            });

            return root;
        }
    }
}