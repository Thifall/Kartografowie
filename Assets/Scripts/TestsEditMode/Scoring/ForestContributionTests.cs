using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules.Forests;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ForestContributionTests : BoardTests
    {
        [Test]
        public void CornerScoresOnceAndBothAxesQualify()
        {
            var board = ScoringBoard.Capture(CreateGrid("LG/G."));
            Assert.AreEqual(Vector2Int.zero, new ForestWatchRule().Evaluate(board).Contributions.Single().Cells.Single());
            Assert.AreEqual(Vector2Int.zero, new ForestTowerRule().Evaluate(board).Contributions.Single().Cells.Single());
            var lines = new GroveRule().Evaluate(board);
            Assert.AreEqual(2, lines.Total);
            CollectionAssert.AreEqual(new[] { ScoreGeometry.Row, ScoreGeometry.Column },
                lines.Contributions.Select(c => c.Geometry));
            CollectionAssert.AreEqual(new[] { Vector2Int.zero, Vector2Int.right }, lines.Contributions[0].Cells);
        }

        [TestCase("GLGLG", 9)]
        [TestCase("GL.G", 0)]
        public void OnlyConnectedMountainsEarnPoints(string layout, int points)
        {
            var board = ScoringBoard.Capture(CreateGrid(layout));
            var score = new MountainWildsRule().Evaluate(board);
            Assert.AreEqual(points, score.Total);
            if (points > 0)
                CollectionAssert.AreEquivalent(new[] { 0, 2, 4 }, score.Contributions.Select(c => c.Cells.Single().x));
        }

        [Test]
        public void EmptyMapScoresNothing()
        {
            var board = ScoringBoard.Capture(CreateGrid(".."));
            Assert.Zero(new ForestWatchRule().Evaluate(board).Total);
            Assert.Zero(new ForestTowerRule().Evaluate(board).Total);
            Assert.Zero(new GroveRule().Evaluate(board).Total);
        }
    }
}
