using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules.Villages;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class VillageContributionTests : BoardTests
    {
        [TestCase("VVVVV", 0)]
        [TestCase("VVVVVV", 8)]
        public void ColonyHasASixCellMinimum(string layout, int points)
        {
            var score = new ColonyRule().Evaluate(ScoringBoard.Capture(CreateGrid(layout)));
            Assert.AreEqual(points, score.Total);
            if (points > 0) Assert.AreEqual(6, score.Contributions.Single().Cells.Count);
        }

        [Test]
        public void FertilePlainsAwardsThreeTerrainTypesOnce()
        {
            var board = ScoringBoard.Capture(CreateGrid("LVVP/.WW."));
            var award = new FertilePlainsRule().Evaluate(board).Contributions.Single();
            Assert.AreEqual(3, award.Points);
            Assert.AreEqual(2, award.Cells.Count);
        }

        [TestCase("VVVVVV.VVVVVV", 12, 7)]
        [TestCase("VVVVVVVV.VVVVV.VVVVV", 10, 9)]
        public void OnlyOneRunnerUpEarnsPoints(string layout, int points, int start)
        {
            var board = ScoringBoard.Capture(CreateGrid(layout));
            var award = new FortificationsRule().Evaluate(board).Contributions.Single();
            Assert.AreEqual(points, award.Points);
            CollectionAssert.AreEqual(Enumerable.Range(start, points / 2), award.Cells.Select(p => p.x));
        }

        [Test]
        public void DiagonalTiesIgnoreInputOrderAndMountainNeighbors()
        {
            var board = ScoringBoard.Capture(CreateGrid("V..GVV/.V...."));
            var reversed = board.Positions.Reverse().ToDictionary(p => p, p => board[p]);
            var copy = new ScoringBoard(board.Min, board.Width, board.Height, p => reversed[p]);
            foreach (var state in new[] { board, copy })
            {
                var award = new GreatCityRule().Evaluate(state).Contributions.Single();
                Assert.AreEqual(Vector2Int.zero, award.Cells.Single());
                Assert.AreEqual(1, award.Points);
            }
        }
    }
}
