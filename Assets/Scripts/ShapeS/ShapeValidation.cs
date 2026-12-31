using System.Collections.Generic;
using UnityEngine;

namespace Kartografowie.Shapes
{
    public static class ShapeValidation
    {
        public static IEnumerable<string> Errors(IEnumerable<ShapeDefinition> definitions)
        {
            var ids = new HashSet<string>();
            foreach (var shape in definitions)
            {
                if (!shape) { yield return "Missing definition"; continue; }
                if (string.IsNullOrWhiteSpace(shape.ShapeId)) yield return $"{shape.name}: missing ID";
                else if (!ids.Add(shape.ShapeId)) yield return $"{shape.name}: duplicate ID {shape.ShapeId}";
                if (shape.Cells.Count == 0) yield return $"{shape.name}: empty footprint";
                var seen = new HashSet<Vector2Int>();
                foreach (var cell in shape.Cells)
                    if (!seen.Add(cell)) yield return $"{shape.name}: duplicate cell {cell}";
            }
        }
    }
}
