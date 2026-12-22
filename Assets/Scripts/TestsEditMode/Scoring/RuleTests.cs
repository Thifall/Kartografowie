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
        [TestCase(typeof(Umocnienia), ".", 0)]
        [TestCase(typeof(Umocnienia), "VVVVVV", 0)]
        [TestCase(typeof(Umocnienia), "VVVVVVVV/......../VVVVV.../......../VV......", 10)]
        [TestCase(typeof(Umocnienia), "VVVVVV/....../VVVVVV", 12)]
        [TestCase(typeof(Umocnienia), "VVVVVVVV/......../VVVVV.../......../VVVVV...", 10)]
        [TestCase(typeof(Umocnienia), "VVVVVVVV/......../VVVVVVVV/......../VVV.....", 16)]
        [TestCase(typeof(Umocnienia), "V./.V", 2)]
        [TestCase(typeof(DolinaMagow), "G./.W", 0)]
        [TestCase(typeof(DolinaMagow), "G./.P", 0)]
        [TestCase(typeof(DolinaMagow), "GW", 2)]
        [TestCase(typeof(DolinaMagow), "GP", 1)]
        [TestCase(typeof(DolinaMagow), "GWG", 2)]
        [TestCase(typeof(DolinaMagow), "GPG", 1)]
        [TestCase(typeof(DolinaMagow), "WGP", 3)]
        [TestCase(typeof(DolinaMagow), "W/G/W", 4)]
        [TestCase(typeof(ZlotySpichlerz), "F", 3)]
        [TestCase(typeof(ZlotySpichlerz), "PR", 0)]
        [TestCase(typeof(ZlotySpichlerz), "W./.R", 0)]
        [TestCase(typeof(ZlotySpichlerz), "WR", 1)]
        [TestCase(typeof(ZlotySpichlerz), "RWR", 1)]
        [TestCase(typeof(ZlotySpichlerz), "WRW", 2)]
        [TestCase(typeof(ZlotySpichlerz), "FW", 4)]
        [TestCase(typeof(LesnaWarta), ".../.L./...", 0)]
        [TestCase(typeof(LesnaWarta), ".L./.../...", 1)]
        [TestCase(typeof(LesnaWarta), "L.L/.../...", 2)]
        [TestCase(typeof(LesnaWieza), "L.", 0)]
        [TestCase(typeof(LesnaWieza), ".P./WLX/.G.", 1)]
        [TestCase(typeof(LesnaWieza), "LP/G.", 1)]
        [TestCase(typeof(Zagajnik), "G", 0)]
        [TestCase(typeof(Zagajnik), "L", 2)]
        [TestCase(typeof(Zagajnik), "LL./..L", 5)]
        [TestCase(typeof(GorskieOstepy), "GL", 0)]
        [TestCase(typeof(GorskieOstepy), "GLLG", 6)]
        [TestCase(typeof(GorskieOstepy), "GLGLG", 9)]
        [TestCase(typeof(Kolonia), "VVVVV", 0)]
        [TestCase(typeof(Kolonia), "VVVVVV", 8)]
        [TestCase(typeof(Kolonia), "VVVVVV.VVVVVV", 16)]
        [TestCase(typeof(WielkieMiasto), "VVG", 0)]
        [TestCase(typeof(WielkieMiasto), "VV.V", 2)]
        [TestCase(typeof(WielkieMiasto), "VVVG.V", 1)]
        [TestCase(typeof(ZyzneRowniny), ".W./PVP/.W.", 0)]
        [TestCase(typeof(ZyzneRowniny), ".W./PVL/...", 3)]
        [TestCase(typeof(ZyzneRowniny), ".W../PVVL/.M..", 3)]
        [TestCase(typeof(RozlegleNabrzeze), "P./.W", 0)]
        [TestCase(typeof(RozlegleNabrzeze), ".../.W./...", 3)]
        [TestCase(typeof(RozlegleNabrzeze), "..../.PW./....", 0)]
        [TestCase(typeof(RozlegleNabrzeze), "...../.P.W./.....", 6)]
        [TestCase(typeof(Kryjowki), "..", 0)]
        [TestCase(typeof(Kryjowki), "GGG/GRG/GGG", 1)]
        [TestCase(typeof(Kryjowki), ".G/G.", 2)]
        [TestCase(typeof(Pogranicze), "G./.M", 0)]
        [TestCase(typeof(Pogranicze), "GX/..", 6)]
        [TestCase(typeof(Pogranicze), "GX/M.", 12)]
        [TestCase(typeof(Pogranicze), "GXW/...", 6)]
        [TestCase(typeof(TraktHandlowy), "../G.", 0)]
        [TestCase(typeof(TraktHandlowy), ".G/G.", 3)]
        [TestCase(typeof(TraktHandlowy), "GG/G.", 6)]
        [TestCase(typeof(UtraconeWlosci), "../..", 0)]
        [TestCase(typeof(UtraconeWlosci), "GG/GX", 6)]
        [TestCase(typeof(UtraconeWlosci), "GGG/G.G/GGG", 3)]
        [TestCase(typeof(UtraconeWlosci), "../.G", 3)]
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
    }
}
