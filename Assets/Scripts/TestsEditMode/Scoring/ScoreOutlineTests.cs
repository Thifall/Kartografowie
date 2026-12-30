using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.Assets.Scripts.Scoring.UI;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ScoreOutlineTests : BoardTests
    {
        [TestCase("VVV/VVV", 10)]
        [TestCase("VVV/V.V/VVV", 16)]
        [TestCase("V./.V", 8)]
        public void OnlyExposedSidesAreDrawn(string layout, int count)
        {
            var board = ScoringBoard.Capture(CreateGrid(layout));
            var groups = board.Groups(Kartografowie.General.CellType.Village).Select(g =>
                new ScoreContribution("test", 3, ScoreGeometry.Group, g));
            var outline = CreateOutline();
            outline.Show(new ScoreBreakdown("test", groups), Vector2.zero, Vector2.one * 32, null, false);
            Assert.AreEqual(count, outline.SegmentCount);
            Assert.IsFalse(outline.raycastTarget);
        }

        [Test]
        public void LinesRemainIndependentAndNewGeometryReplacesOldGeometry()
        {
            var board = ScoringBoard.Capture(CreateGrid("PPP/PPP/.P."));
            var outline = CreateOutline();
            outline.Show(new BorderlandsRule().Evaluate(board), Vector2.zero, Vector2.one, null, false);
            Assert.AreEqual(24, outline.SegmentCount);
            outline.Show(new LostLandsRule().Evaluate(board), Vector2.zero, Vector2.one, null, false);
            Assert.AreEqual(8, outline.SegmentCount);
            outline.Show(new TradeRouteRule().Evaluate(board), Vector2.zero, Vector2.one, null, false);
            Assert.AreEqual(5, outline.SegmentCount);
        }

        private ScoreOutline CreateOutline()
        {
            var go = new GameObject("Outline", typeof(RectTransform));
            go.transform.SetParent(root.transform, false);
            return go.AddComponent<ScoreOutline>();
        }
    }
}
