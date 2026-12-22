using System;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.Assets.Scripts.Scoring.Rules.Forests;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.Rules.Villages;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.Assets.Scripts.Scoring.Rules.Monsters;
using NUnit.Framework;

namespace Kartografowie.TestsEditorMode
{
    public class SoloResultTests
    {
        [Test]
        public void StarsMatchPhysicalCards()
        {
            ScoringRule[] rules =
            {
                new GroveRule(), new MountainWildsRule(), new ForestTowerRule(), new ForestWatchRule(),
                new WideShoreRule(), new MageValleyRule(), new GoldenGranaryRule(), new FieldPondRule(),
                new FortificationsRule(), new GreatCityRule(), new FertilePlainsRule(), new ColonyRule(),
                new HideoutsRule(), new LostLandsRule(), new TradeRouteRule(), new BorderlandsRule()
            };
            CollectionAssert.AreEqual(new[] {22,18,17,25, 27,22,20,24, 20,16,21,16, 20,24,24,24},
                rules.Select(SoloResult.Value));
            Assert.Throws<ArgumentException>(() => SoloResult.Value(new MonsterPenaltyRule()));
            Assert.Throws<ArgumentException>(() => new SoloResult(80, new[] { 5,6,7 }));
        }

        [TestCase(80,54)]
        [TestCase(20,-6)]
        public void DeductExactlyOnce(int total, int rating)
        {
            var result = new SoloResult(total, new[] {5,6,7,8});
            Assert.AreEqual(total, result.Total);
            Assert.AreEqual(26, result.Deduction);
            Assert.AreEqual(rating, result.Rating);
        }

        [TestCase(-30, "Poplamiony Ochlapus", "Bez tytułu")]
        [TestCase(-20, "Gryzmolący Niezdara", "Poplamiony Ochlapus")]
        [TestCase(-10, "Nieudolny Asystent", "Gryzmolący Niezdara")]
        [TestCase(-5, "Amator Hobbysta", "Nieudolny Asystent")]
        [TestCase(0, "Aplikant Geodeta", "Amator Hobbysta")]
        [TestCase(10, "Wędrowny Topograf", "Aplikant Geodeta")]
        [TestCase(20, "Mistrz Kartografii", "Wędrowny Topograf")]
        [TestCase(30, "Legendarny Kartograf", "Mistrz Kartografii")]
        public void TitleBoundaries(int threshold, string title, string previous)
        {
            Assert.AreEqual(previous, SoloResult.TitleFor(threshold - 1));
            Assert.AreEqual(title, SoloResult.TitleFor(threshold));
            Assert.AreEqual(title, SoloResult.TitleFor(threshold + 1));
        }
    }
}
