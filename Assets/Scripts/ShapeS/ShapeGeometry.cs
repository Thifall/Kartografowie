using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Shapes
{
    public static class ShapeGeometry
    {
        public static Vector2Int[] Place(IReadOnlyList<Vector2Int> cells, Vector2Int pivot, ShapePose pose)
        {
            var result = new Vector2Int[cells.Count];
            for (int i = 0; i < result.Length; i++) result[i] = pose.Map(cells[i], pivot);
            return result;
        }

        public static RectInt Bounds(IReadOnlyList<Vector2Int> cells)
        {
            if (cells.Count == 0) return default;
            var min = cells[0];
            var max = min;
            for (int i = 1; i < cells.Count; i++)
            {
                min = Vector2Int.Min(min, cells[i]);
                max = Vector2Int.Max(max, cells[i]);
            }
            return new RectInt(min, max - min + Vector2Int.one);
        }

        public static bool Matches(ShapeDefinition a, ShapeDefinition b) =>
            a.Pivot == b.Pivot && a.Cells.SequenceEqual(b.Cells);

        // Only for translation-invariant fit searches. Never discard an input pose or reorder its cells.
        public static IEnumerable<Vector2Int[]> UniqueLayouts(IReadOnlyList<Vector2Int> cells, Vector2Int pivot)
        {
            if (cells.Count == 0) yield break;
            var seen = new List<HashSet<Vector2Int>>();
            for (int i = 0; i < 8; i++)
            {
                var layout = Place(cells, pivot, new ShapePose(Vector2Int.zero, i % 4, i >= 4));
                var min = Bounds(layout).min;
                var normalized = new HashSet<Vector2Int>(layout.Select(p => p - min));
                if (seen.Any(s => s.SetEquals(normalized))) continue;
                seen.Add(normalized);
                yield return layout;
            }
        }
    }
}
