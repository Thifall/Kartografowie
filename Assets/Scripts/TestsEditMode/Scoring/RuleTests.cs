using System;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Events;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.Assets.Scripts.Scoring.Rules.Forests;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.Rules.Villages;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.Assets.Scripts.Scoring.Rules.Monsters;
using Kartografowie.Assets.Scripts.Scoring.Rules.Coins;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class RuleTests : BoardTests
    {
        [TestCase(typeof(FortificationsRule), ".", 0)]
        [TestCase(typeof(FortificationsRule), "VVVVVV", 0)]
        [TestCase(typeof(FortificationsRule), "VVVVVVVV/......../VVVVV.../......../VV......", 10)]
        [TestCase(typeof(FortificationsRule), "VVVVVV/....../VVVVVV", 12)]
        [TestCase(typeof(FortificationsRule), "VVVVVVVV/......../VVVVV.../......../VVVVV...", 10)]
        [TestCase(typeof(FortificationsRule), "VVVVVVVV/......../VVVVVVVV/......../VVV.....", 16)]
        [TestCase(typeof(FortificationsRule), "V./.V", 2)]
        [TestCase(typeof(MageValleyRule), "G./.W", 0)]
        [TestCase(typeof(MageValleyRule), "G./.P", 0)]
        [TestCase(typeof(MageValleyRule), "GW", 2)]
        [TestCase(typeof(MageValleyRule), "GP", 1)]
        [TestCase(typeof(MageValleyRule), "GWG", 2)]
        [TestCase(typeof(MageValleyRule), "GPG", 1)]
        [TestCase(typeof(MageValleyRule), "WGP", 3)]
        [TestCase(typeof(MageValleyRule), "W/G/W", 4)]
        [TestCase(typeof(GoldenGranaryRule), "F", 3)]
        [TestCase(typeof(GoldenGranaryRule), "PR", 0)]
        [TestCase(typeof(GoldenGranaryRule), "W./.R", 0)]
        [TestCase(typeof(GoldenGranaryRule), "WR", 1)]
        [TestCase(typeof(GoldenGranaryRule), "RWR", 1)]
        [TestCase(typeof(GoldenGranaryRule), "WRW", 2)]
        [TestCase(typeof(GoldenGranaryRule), "FW", 4)]
        [TestCase(typeof(ForestWatchRule), ".../.L./...", 0)]
        [TestCase(typeof(ForestWatchRule), ".L./.../...", 1)]
        [TestCase(typeof(ForestWatchRule), "L.L/.../...", 2)]
        [TestCase(typeof(ForestTowerRule), "L.", 0)]
        [TestCase(typeof(ForestTowerRule), ".P./WLX/.G.", 1)]
        [TestCase(typeof(ForestTowerRule), "LP/G.", 1)]
        [TestCase(typeof(GroveRule), "G", 0)]
        [TestCase(typeof(GroveRule), "L", 2)]
        [TestCase(typeof(GroveRule), "LL./..L", 5)]
        [TestCase(typeof(MountainWildsRule), "GL", 0)]
        [TestCase(typeof(MountainWildsRule), "GLLG", 6)]
        [TestCase(typeof(MountainWildsRule), "GLGLG", 9)]
        [TestCase(typeof(ColonyRule), "VVVVV", 0)]
        [TestCase(typeof(ColonyRule), "VVVVVV", 8)]
        [TestCase(typeof(ColonyRule), "VVVVVV.VVVVVV", 16)]
        [TestCase(typeof(GreatCityRule), "VVG", 0)]
        [TestCase(typeof(GreatCityRule), "VV.V", 2)]
        [TestCase(typeof(GreatCityRule), "VVVG.V", 1)]
        [TestCase(typeof(FertilePlainsRule), ".W./PVP/.W.", 0)]
        [TestCase(typeof(FertilePlainsRule), ".W./PVL/...", 3)]
        [TestCase(typeof(FertilePlainsRule), ".W../PVVL/.M..", 3)]
        [TestCase(typeof(WideShoreRule), "P./.W", 0)]
        [TestCase(typeof(WideShoreRule), ".../.W./...", 3)]
        [TestCase(typeof(WideShoreRule), "..../.PW./....", 0)]
        [TestCase(typeof(WideShoreRule), "...../.P.W./.....", 6)]
        [TestCase(typeof(HideoutsRule), "..", 0)]
        [TestCase(typeof(HideoutsRule), "GGG/GRG/GGG", 1)]
        [TestCase(typeof(HideoutsRule), ".G/G.", 2)]
        [TestCase(typeof(BorderlandsRule), "G./.M", 0)]
        [TestCase(typeof(BorderlandsRule), "GX/..", 6)]
        [TestCase(typeof(BorderlandsRule), "GX/M.", 12)]
        [TestCase(typeof(BorderlandsRule), "GXW/...", 6)]
        [TestCase(typeof(TradeRouteRule), "../G.", 0)]
        [TestCase(typeof(TradeRouteRule), ".G/G.", 3)]
        [TestCase(typeof(TradeRouteRule), "GG/G.", 6)]
        [TestCase(typeof(LostLandsRule), "../..", 0)]
        [TestCase(typeof(LostLandsRule), "GG/GX", 6)]
        [TestCase(typeof(LostLandsRule), "GGG/G.G/GGG", 3)]
        [TestCase(typeof(LostLandsRule), "../.G", 3)]
        [TestCase(typeof(MonsterPenaltyRule), "M.M", -1)]
        [TestCase(typeof(MonsterPenaltyRule), "MPM", 0)]
        public void Score(Type type, string layout, int expected)
        {
            var rule = (ScoringRule)Activator.CreateInstance(type);
            Assert.AreEqual(expected, rule.CalculateScore(CreateGrid(layout)));
        }

        [Test]
        public void MountainPaysOnceAndCoinScoresEverySeason()
        {
            var grid = CreateGrid(".P./PGP/...");
            var drawn = ScriptableObject.CreateInstance<ShapeDrawnEventSO>();
            var added = ScriptableObject.CreateInstance<OnCoinAddedEventSO>();
            try
            {
                using var tracker = new CoinTracker(drawn, added, grid);
                var rule = new CoinsScoringRule(tracker);
                drawn.RaiseOnShapeDrawnEvent(null);
                Assert.AreEqual(0, rule.CalculateScore(grid));
                grid.GetSquareByPosition(new Vector2Int(1,2)).CellState.SetCellType(CellType.Field);
                drawn.RaiseOnShapeDrawnEvent(null);
                Assert.AreEqual(1, rule.CalculateScore(grid));
                drawn.RaiseOnShapeDrawnEvent(null);
                Assert.AreEqual(1, rule.CalculateScore(grid));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(drawn);
                UnityEngine.Object.DestroyImmediate(added);
            }
        }

        [Test]
        public void BonusShapeAndMountainAwardSeparateCoinsOnlyOnce()
        {
            var grid = CreateGrid(".P./PGP/.P.");
            var bonus = root.AddComponent<Kartografowie.Shapes.Shape>();
            bonus.IsBonusShape = true;
            var drawn = ScriptableObject.CreateInstance<ShapeDrawnEventSO>();
            var added = ScriptableObject.CreateInstance<OnCoinAddedEventSO>();
            try
            {
                int events = 0;
                added.OnCoinAdded += () => events++;
                using var tracker = new CoinTracker(drawn, added, grid, () => "farmland");
                var rule = new CoinsScoringRule(tracker);
                var board = ScoringBoard.Capture(grid);
                drawn.RaiseOnShapeDrawnEvent(bonus);
                var first = rule.Evaluate(board);
                drawn.RaiseOnShapeDrawnEvent(null);
                Assert.AreEqual(2, rule.Evaluate(board).Total);
                Assert.AreEqual(2, events);
                Assert.AreEqual(ScoreGeometry.CardCoin, first.Contributions[0].Geometry);
                Assert.AreEqual("farmland", first.Contributions[0].SourceId);
                Assert.AreEqual(ScoreGeometry.MountainCoin, first.Contributions[1].Geometry);
                Assert.AreEqual(Vector2Int.one, first.Contributions[1].Cells[0]);
                drawn.RaiseOnShapeDrawnEvent(bonus);
                Assert.AreEqual(3, tracker.CoinsCount);
                Assert.AreEqual(2, first.Contributions.Count);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(drawn);
                UnityEngine.Object.DestroyImmediate(added);
            }
        }
    }
}
