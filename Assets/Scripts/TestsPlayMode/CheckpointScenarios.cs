using System.Collections;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        [UnityTest]
        public IEnumerator CheckpointsExcludeUncommittedInput()
        {
            yield return Scenario(false, true, true);
            var deck = Find<DeckManager>();
            var preview = Find<ShapePreview>();
            var initial = deck.CaptureSession();
            Assert.AreEqual(121, initial.board.Length);
            Assert.AreEqual(4, initial.edicts.Distinct().Count());
            Assert.AreEqual(SessionCatalog.MapA, initial.map);
            Assert.IsTrue(initial.assisted);
            deck.DrawCard();
            var drawn = deck.CaptureSession();
            Assert.AreEqual(initial.remaining[0], drawn.currentCard);
            Assert.AreEqual("Placement", drawn.phase);
            preview.RotateShape();
            preview.FlipShape();
            Assert.AreEqual(UnityEngine.JsonUtility.ToJson(drawn), UnityEngine.JsonUtility.ToJson(deck.CaptureSession()));
            preview.FlipShape();
            preview.RotateShape(true);
            Assert.IsTrue(PlaceFirst(deck, Find<GridManager>(), preview));
            yield return WaitForTurn(deck);
            CollectionAssert.AreEqual(initial.board, drawn.board);
            CollectionAssert.AreNotEqual(initial.board, deck.CaptureSession().board);
            drawn.season = "Winter";
            drawn.elapsed = drawn.Limit;
            Assert.IsFalse(drawn.Finished);
            drawn.phase = "Finished";
            Assert.IsTrue(drawn.Finished);
        }
    }
}
