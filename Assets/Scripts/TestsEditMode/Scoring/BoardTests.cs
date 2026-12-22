using System;
using System.Collections.Generic;
using System.Reflection;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public abstract class BoardTests
    {
        protected GameObject root;

        [TearDown]
        public void TearDown()
        {
            if (root != null)
                UnityEngine.Object.DestroyImmediate(root);
        }

        protected GridManager CreateGrid(string layout)
        {
            root = new GameObject(GetType().Name);
            var grid = root.AddComponent<GridManager>();
            // Avoid GridManager.Start scanning the open scene in Edit Mode.
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var cells = typeof(GridManager).GetField("gridCells", flags)?.GetValue(grid)
                as Dictionary<Vector2Int, GridCell>;
            var awake = typeof(GridCell).GetMethod("Awake", flags);
            Assert.NotNull(cells, "GridManager.gridCells");
            Assert.NotNull(awake, "GridCell.Awake");

            var rows = layout.Split('/');
            for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
            {
                var type = rows[y][x] switch
                {
                    'G' => CellType.Mountain,
                    'V' => CellType.Village,
                    'X' => CellType.Chasm,
                    'M' => CellType.Monster,
                    'R' => CellType.Default,
                    'F' => CellType.Field,
                    'P' => CellType.Field,
                    'W' => CellType.Water,
                    'L' => CellType.Forest,
                    '.' => CellType.Default,
                    _ => throw new ArgumentException(layout)
                };
                var position = new Vector2Int(x, y);
                var child = new GameObject(position.ToString());
                child.transform.SetParent(root.transform);
                var cell = child.AddComponent<GridCell>();
                cell.GridPosition = position;
                if (cell.CellState == null)
                    awake.Invoke(cell, null);
                if (rows[y][x] == 'R' || rows[y][x] == 'F')
                {
                    typeof(GridCell).GetProperty(nameof(GridCell.CellState)).SetValue(cell,
                        new Kartografowie.Assets.Scripts.Grid.Core.CellState(new Kartografowie.Assets.Scripts.Grid.Core.CellConfig { HasRuins = true }));
                    Assert.IsTrue(cell.HasRuins);
                }
                cell.CellState.SetCellType(type);
                cells.Add(position, cell);
                AssertCell(grid, position, type);
            }
            return grid;
        }

        protected static void AssertCell(GridManager grid, Vector2Int position, CellType expected)
        {
            Assert.IsTrue(grid.TryGetCell(position, out var cell), $"Missing cell at {position}");
            Assert.AreEqual(position, cell.GridPosition);
            Assert.AreEqual(expected, cell.CurrentCellType, $"Cell at {position}");
        }
    }
}
