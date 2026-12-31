using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.UI;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public sealed class ScoreReadabilityTests : BoardTests
    {
        [Test]
        public void PondSeparatesEqualAwardsByTerrain()
        {
            var board = ScoringBoard.Capture(CreateGrid("PWP"));
            var score = new FieldPondRule().Evaluate(board);
            string terms = ScoreDetails.Describe(score, board);
            Assert.That(terms, Does.Contain("Pola   2 × 1 pkt"));
            Assert.That(terms, Does.Contain("Woda   1 × 1 pkt"));
            Assert.AreEqual(3, score.Total);
        }

        [Test]
        public void CrossingLinesRetainTwoNamedTerms()
        {
            var board = ScoringBoard.Capture(CreateGrid(".P./PPP/.P."));
            var score = new BorderlandsRule().Evaluate(board);
            string terms = ScoreDetails.Describe(score, board);
            Assert.That(terms, Does.Contain("Rzędy   1 × 6 pkt"));
            Assert.That(terms, Does.Contain("Kolumny   1 × 6 pkt"));
            Assert.AreEqual(12, score.Total);
        }

        [Test]
        public void CardCoinsNeedNoArtificialCoordinates()
        {
            var coins = new ScoreBreakdown("scoring.coins", new[]
            {
                new ScoreContribution("scoring.coins", 1, ScoreGeometry.CardCoin, new Vector2Int[0]),
                new ScoreContribution("scoring.coins", 1, ScoreGeometry.MountainCoin, new[] { Vector2Int.one })
            });
            var terms = ScoreDetails.Describe(coins, null);
            Assert.That(terms, Does.Contain("Z kart"));
            Assert.That(terms, Does.Contain("Z gór"));
        }
    }
}
