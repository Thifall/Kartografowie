using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class WaterContributionTests : BoardTests
    {
        [Test]
        public void GranaryCountsWaterOnceBetweenCoveredAndEmptyRuins()
        {
            var score = new GoldenGranaryRule().Evaluate(ScoringBoard.Capture(CreateGrid("FWR")));
            CollectionAssert.AreEqual(new[] { 3, 1 }, score.Contributions.Select(c => c.Points));
            Assert.AreEqual(Vector2Int.right, score.Contributions.Last().Cells.Single());
        }

        [Test]
        public void ValleyCountsTerrainNotMountainContacts()
        {
            var score = new MageValleyRule().Evaluate(ScoringBoard.Capture(CreateGrid("GWGP")));
            CollectionAssert.AreEqual(new[] { 2, 1 }, score.Contributions.Select(c => c.Points));
        }

        [TestCase("..../.WW./....", 3)]
        [TestCase("..../.WWP/....", 0)]
        [TestCase("..../WWW./....", 0)]
        public void ShoreAwardsTheWholeGroup(string layout, int points)
        {
            var score = new WideShoreRule().Evaluate(ScoringBoard.Capture(CreateGrid(layout)));
            Assert.AreEqual(points, score.Total);
            if (points == 0) return;
            var group = score.Contributions.Single();
            Assert.AreEqual(ScoreGeometry.Group, group.Geometry);
            CollectionAssert.AreEqual(new[] { Vector2Int.one, new Vector2Int(2, 1) }, group.Cells);
        }
    }
}
