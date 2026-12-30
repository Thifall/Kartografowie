using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    public readonly struct ScoringCell
    {
        public CellType Terrain { get; }
        public bool HasRuins { get; }
        public bool Occupied => Terrain != CellType.Default;

        public ScoringCell(CellType terrain, bool hasRuins = false)
        {
            Terrain = terrain;
            HasRuins = hasRuins;
        }
    }

    // Always use full map coordinates. A viewport must not introduce scoring edges.
    public sealed class ScoringBoard
    {
        private readonly ScoringCell[,] cells;
        public Vector2Int Min { get; }
        public Vector2Int Max { get; }
        public int Width => cells.GetLength(0);
        public int Height => cells.GetLength(1);
        public ScoringCell this[Vector2Int p] => cells[p.x - Min.x, p.y - Min.y];

        public ScoringBoard(Vector2Int min, int width, int height, Func<Vector2Int, ScoringCell> read)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
            Min = min;
            Max = min + new Vector2Int(width - 1, height - 1);
            cells = new ScoringCell[width, height];
            foreach (var p in Positions)
                cells[p.x - min.x, p.y - min.y] = read(p);
        }

        public static ScoringBoard Capture(GridManager grid)
        {
            var (left, right, bottom, top) = grid.GetGridBounds();
            return new ScoringBoard(new Vector2Int(left, bottom), right - left + 1, top - bottom + 1, p =>
            {
                if (!grid.TryGetCell(p, out var cell))
                    throw new InvalidOperationException($"Missing grid cell at {p}");
                return new ScoringCell(cell.CurrentCellType, cell.HasRuins);
            });
        }

        public IEnumerable<Vector2Int> Positions
        {
            get
            {
                for (int y = Min.y; y <= Max.y; y++)
                for (int x = Min.x; x <= Max.x; x++)
                    yield return new Vector2Int(x, y);
            }
        }

        public bool IsEdge(Vector2Int p) =>
            p.x == Min.x || p.x == Max.x || p.y == Min.y || p.y == Max.y;

        public IEnumerable<Vector2Int> Neighbors(Vector2Int p)
        {
            if (p.x > Min.x) yield return p + Vector2Int.left;
            if (p.x < Max.x) yield return p + Vector2Int.right;
            if (p.y > Min.y) yield return p + Vector2Int.down;
            if (p.y < Max.y) yield return p + Vector2Int.up;
        }

        public IEnumerable<(ScoreGeometry geometry, Vector2Int[] cells)> Lines()
        {
            for (int y = Min.y; y <= Max.y; y++)
            {
                var row = new Vector2Int[Width];
                for (int i = 0; i < Width; i++) row[i] = new Vector2Int(Min.x + i, y);
                yield return (ScoreGeometry.Row, row);
            }
            for (int x = Min.x; x <= Max.x; x++)
            {
                var column = new Vector2Int[Height];
                for (int i = 0; i < Height; i++) column[i] = new Vector2Int(x, Min.y + i);
                yield return (ScoreGeometry.Column, column);
            }
        }

        // Stable bottom-to-top, left-to-right seed order also resolves equal-size groups.
        public IEnumerable<IReadOnlyList<Vector2Int>> Groups(CellType terrain)
        {
            var visited = new HashSet<Vector2Int>();
            foreach (var seed in Positions)
            {
                if (this[seed].Terrain != terrain || !visited.Add(seed)) continue;
                var group = new List<Vector2Int> { seed };
                for (int i = 0; i < group.Count; i++)
                foreach (var n in Neighbors(group[i]))
                    if (this[n].Terrain == terrain && visited.Add(n))
                        group.Add(n);
                yield return group.AsReadOnly();
            }
        }
    }
}
