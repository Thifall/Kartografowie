using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kartografowie.Shapes
{
    [CreateAssetMenu(menuName = "Gameplay/Shape Definition")]
    public sealed class ShapeDefinition : ScriptableObject
    {
        [SerializeField, HideInInspector] private string shapeId = Guid.NewGuid().ToString("N");
        [SerializeField] private Vector2Int pivot;
        [SerializeField] private Vector2Int[] cells = Array.Empty<Vector2Int>();
        [NonSerialized] private IReadOnlyList<Vector2Int> view;

        public string ShapeId => shapeId;
        public Vector2Int Pivot => pivot;
        public IReadOnlyList<Vector2Int> Cells => view ??= Array.AsReadOnly(cells);

#if UNITY_EDITOR
        private void OnValidate()
        {
            view = null;
            if (string.IsNullOrEmpty(shapeId)) shapeId = Guid.NewGuid().ToString("N");
        }
#endif
    }
}
