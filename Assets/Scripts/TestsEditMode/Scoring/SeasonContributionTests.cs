using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules.Monsters;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class SeasonContributionTests : BoardTests
    {
        [TestCase("MRM", -1)]
        [TestCase("MFM", 0)]
        public void PenaltyBelongsToTheEmptyCell(string layout, int points)
        {
            var score = new MonsterPenaltyRule().Evaluate(ScoringBoard.Capture(CreateGrid(layout)));
            Assert.AreEqual(points, score.Total);
            if (points != 0)
                Assert.AreEqual(Vector2Int.right, score.Contributions.Single().Cells.Single());
        }
    }
}
