using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ContributionTests : BoardTests
    {
        [TestCase("PWP", 3)]
        [TestCase("P./.W", 0)]
        public void PondCountsEachQualifyingCellOnce(string layout, int expected)
        {
            var grid = CreateGrid(layout);
            var board = ScoringBoard.Capture(grid);
            var rule = new FieldPondRule();
            var score = rule.Evaluate(board);
            Assert.AreEqual(expected, score.Total);
            Assert.AreEqual(expected, score.Contributions.Count);
            Assert.AreEqual(expected, rule.CalculateScore(grid));
            Assert.AreEqual(expected, rule.Evaluate(board).Total);
            Assert.IsTrue(score.Contributions.All(c => c.RuleKey == rule.Key &&
                c.Geometry == ScoreGeometry.Cell && c.Points == 1));
            if (expected > 0)
                CollectionAssert.AreEqual(board.Positions, score.Contributions.Select(c => c.Cells.Single()));
        }
    }
}
