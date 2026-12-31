#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Kartografowie.Shapes
{
    [CustomEditor(typeof(ShapeDefinition))]
    public sealed class ShapeDefinitionEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            var definition = (ShapeDefinition)target;
            EditorGUILayout.LabelField("Shape ID", definition.ShapeId);
            DrawDefaultInspector();
            if (definition.Cells.Count == 0)
            {
                EditorGUILayout.HelpBox("The shape has no cells.", MessageType.Warning);
                return;
            }

            var bounds = ShapeGeometry.Bounds(definition.Cells);
            var min = Vector2Int.Min(bounds.min, definition.Pivot);
            var max = Vector2Int.Max(bounds.max - Vector2Int.one, definition.Pivot);
            var area = GUILayoutUtility.GetRect(1, 150, GUILayout.ExpandWidth(true));
            if (Event.current.type != EventType.Repaint) return;
            float size = Mathf.Min(32, area.width / (max.x - min.x + 1f), area.height / (max.y - min.y + 1f));
            var center = ((Vector2)min + max) * .5f;
            Vector2 Point(Vector2Int p) => area.center + Vector2.Scale((Vector2)p - center, new Vector2(size, -size));
            foreach (var cell in definition.Cells)
            {
                var rect = new Rect(Vector2.zero, Vector2.one * Mathf.Max(1, size - 2)) { center = Point(cell) };
                EditorGUI.DrawRect(rect, new Color(.22f, .62f, .53f));
            }
            var pivot = Point(definition.Pivot);
            var tint = new Color(1f, .74f, .13f);
            EditorGUI.DrawRect(new Rect(pivot.x - 6, pivot.y - 1, 12, 2), tint);
            EditorGUI.DrawRect(new Rect(pivot.x - 1, pivot.y - 6, 2, 12), tint);
        }
    }
}
#endif
