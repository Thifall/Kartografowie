using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.Assets.Scripts.Scoring.Rules.Forests;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.Rules.Villages;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.General;
using NUnit.Framework;

namespace Kartografowie.TestsEditorMode
{
    public class SeasonTests
    {
        [TestCase(0)]
        [TestCase(1)]
        public void LimitsAndFinalState(int excess)
        {
            var progress = new SeasonProgress();
            foreach (int limit in new[] { 8, 8, 7, 6 })
            {
                Assert.AreEqual(limit, progress.Limit);
                Assert.AreEqual(0, progress.Elapsed);
                progress.Add(limit - 1);
                progress.Add(0);
                Assert.IsFalse(progress.Advance());
                progress.Add(1 + excess);
                Assert.AreEqual(limit + excess, progress.Elapsed);
                Assert.IsTrue(progress.Advance());
            }
            Assert.IsTrue(progress.Finished);
            Assert.AreEqual(Seasons.Winter, progress.Current);
            Assert.IsFalse(progress.Advance());
            Assert.IsFalse(progress.Advance());
        }

        [TestCase(false, 3, 6, 12, 9)]
        [TestCase(true, 10, 6, 5, 9)]
        public void EdictPairs(bool swap, int spring, int summer, int autumn, int winter)
        {
            ScoringRule[] cards = { new GroveRule(), new FieldPondRule(), new ColonyRule(), new HideoutsRule() };
            var deal = cards.ToArray();
            if (swap) (deal[0], deal[3]) = (deal[3], deal[0]);
            var context = new ScoringContext(deal);
            int i = 0;
            foreach (int expected in new[] { spring, summer, autumn, winter })
            {
                var season = (Seasons)i++;
                foreach (var slot in context.ActiveEdicts(season))
                    context.SetScore(season, slot, 1 << System.Array.IndexOf(cards, context.Cards[slot]));
                Assert.AreEqual(expected, context.ActiveEdicts(season).Sum(key => context.GetScore(season,key)));
            }
            Assert.AreEqual(30, context.TotalScore);
        }
    }
}
