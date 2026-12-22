using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class FieldPondRuleTests : BoardTests
    {
        [TestCase("..", 0, TestName = "T01_Empty")]
        [TestCase("PP", 0, TestName = "T02_FieldsOnly")]
        [TestCase("WW", 0, TestName = "T03_WaterOnly")]
        [TestCase("PW", 2, TestName = "T04_Horizontal")]
        [TestCase("W/P", 2, TestName = "T05_Vertical")]
        [TestCase("P./.W", 0, TestName = "T06_Diagonal")]
        [TestCase("PWP", 3, TestName = "T07_SharedWater")]
        [TestCase("WPW", 3, TestName = "T08_SharedField")]
        [TestCase(".P./PWP/.P.", 5, TestName = "T09_SurroundedWater")]
        [TestCase("PW/WP", 4, TestName = "T10_Checkerboard")]
        [TestCase("PLW", 0, TestName = "T11_ForestBetween")]
        [TestCase("PW.WP", 4, TestName = "T12_SeparatePairs")]
        public void CalculateScore_CountsEachEligibleCellOnce(string layout, int expected)
        {
            var grid = CreateGrid(layout);
            Assert.AreEqual(expected, new FieldPondRule().CalculateScore(grid), layout);
        }

        [Test]
        public void T13_RepeatedScoringPreservesCells()
        {
            var grid = CreateGrid("PWP");
            var rule = new FieldPondRule();
            Assert.AreEqual(3, rule.CalculateScore(grid));
            Assert.AreEqual(3, rule.CalculateScore(grid));
            AssertCell(grid, Vector2Int.zero, CellType.Field);
            AssertCell(grid, Vector2Int.right, CellType.Water);
            AssertCell(grid, new Vector2Int(2, 0), CellType.Field);
        }

    }
}
