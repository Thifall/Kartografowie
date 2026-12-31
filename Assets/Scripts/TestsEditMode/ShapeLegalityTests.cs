using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ShapeLegalityTests : BoardTests
    {
        [TestCase(".R./...", false)]
        [TestCase("R../...", true)]
        [TestCase("R.G/...", false)]
        [TestCase("R.X/...", false)]
        [TestCase("R.V/...", false)]
        public void OnlyOccupiedOffsetsCanCoverRuins(string board, bool expected)
        {
            var grid = CreateGrid(board);
            var definition = AssetDatabase.LoadAssetAtPath<ShapeDefinition>("Assets/Data/Shapes/DoubleTwoStackSplit.asset");
            var move = new ShapeMove();
            move.Select(new ShapeOption(definition));
            move.Point(Vector2Int.right, true);
            Assert.AreEqual(expected, ShapeLegality.CanPlace(grid, move, true));
            move.Rotate(false);
            Assert.IsFalse(ShapeLegality.CanPlace(grid, move, false));
            move.Rotate(true);
            Assert.AreEqual(expected, ShapeLegality.CanPlace(grid, move, true));
        }
    }
}
