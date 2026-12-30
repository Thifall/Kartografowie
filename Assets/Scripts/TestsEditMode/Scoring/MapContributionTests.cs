using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class MapContributionTests : BoardTests
    {
        [TestCase(".P./PPP/.P.", 12)]
        [TestCase(".P./P.P/.P.", 0)]
        public void IntersectionBelongsToBothLines(string layout, int points)
        {
            var score = new BorderlandsRule().Evaluate(ScoringBoard.Capture(CreateGrid(layout)));
            Assert.AreEqual(points, score.Total);
            Assert.AreEqual(points / 6, score.Contributions.Count(c => c.Cells.Contains(Vector2Int.one)));
        }

        [TestCase("P./..", 1)]
        [TestCase(".P/P.", 2)]
        public void RoutesRunDownAndRight(string layout, int length)
        {
            var award = new TradeRouteRule().Evaluate(ScoringBoard.Capture(CreateGrid(layout))).Contributions.Single();
            Assert.AreEqual(3, award.Points);
            Assert.AreEqual(length, award.Cells.Count);
            Assert.AreEqual(new Vector2Int(0, length - 1), award.Cells.First());
            Assert.AreEqual(new Vector2Int(length - 1, 0), award.Cells.Last());
        }

        [Test]
        public void TiedSquaresHaveOneFrame()
        {
            var award = new LostLandsRule().Evaluate(ScoringBoard.Capture(CreateGrid("PPP/PPP"))).Contributions.Single();
            Assert.AreEqual(6, award.Points);
            CollectionAssert.AreEquivalent(new[] { Vector2Int.zero, Vector2Int.right, Vector2Int.up, Vector2Int.one }, award.Cells);
        }

        [TestCase("PPP/PRP/PPP", 1)]
        [TestCase("PPP/PFP/PPP", 0)]
        public void HideoutRequiresAnEmptyRuinOrEmptyCell(string layout, int points)
        {
            Assert.AreEqual(points, new HideoutsRule().Evaluate(ScoringBoard.Capture(CreateGrid(layout))).Total);
        }
    }
}
