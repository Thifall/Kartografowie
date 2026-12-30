using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ScoringBoardTests : BoardTests
    {
        [Test]
        public void CoveringRuinsDoesNotChangeCapturedState()
        {
            var grid = CreateGrid("R.");
            var before = ScoringBoard.Capture(grid);
            var p = Vector2Int.zero;
            Assert.IsTrue(grid.TryGetCell(p, out var cell));
            cell.CellState.SetCellType(CellType.Field);
            var after = ScoringBoard.Capture(grid);
            Assert.IsTrue(before[p].HasRuins && !before[p].Occupied);
            Assert.IsTrue(after[p].HasRuins && after[p].Occupied);
            Assert.AreEqual(CellType.Field, after[p].Terrain);
        }

        [Test]
        public void FullBoundsSurviveAnOffsetOrCroppedView()
        {
            var board = new ScoringBoard(new Vector2Int(-5, -5), 11, 11, _ => default);
            Assert.AreEqual(121, board.Positions.Count());
            Assert.AreEqual(2, board.Neighbors(board.Min).Count());
            Assert.AreEqual(3, board.Neighbors(new Vector2Int(0, 5)).Count());
            Assert.IsFalse(board.IsEdge(Vector2Int.zero));
            CollectionAssert.AreEquivalent(new[] { Vector2Int.left, Vector2Int.right,
                Vector2Int.up, Vector2Int.down }, board.Neighbors(Vector2Int.zero));
        }
    }
}
