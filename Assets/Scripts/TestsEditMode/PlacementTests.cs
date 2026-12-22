using System.Linq;
using System.Collections.Generic;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class PlacementTests : BoardTests
    {
        [TestCase(0, true, "00 01 02 12 22 21 20 10")]
        [TestCase(0, false, "00 10 20 21 22 12 02 01")]
        [TestCase(1, true, "20 10 00 01 02 12 22 21")]
        [TestCase(1, false, "20 21 22 12 02 01 00 10")]
        [TestCase(2, true, "02 12 22 21 20 10 00 01")]
        [TestCase(2, false, "02 01 00 10 20 21 22 12")]
        [TestCase(3, true, "22 21 20 10 00 01 02 12")]
        [TestCase(3, false, "22 12 02 01 00 10 20 21")]
        public void Rings(int corner, bool clockwise, string expected)
        {
            var order = ShapeValidator.RingOrder(0, 2, 0, 2, (AmbushStartingCorner)corner, clockwise);
            Assert.AreEqual(expected + " 11", string.Join(" ", order.Select(v => $"{v.x}{v.y}")));
        }

        [TestCase(1,4)]
        [TestCase(4,1)]
        [TestCase(1,1)]
        [TestCase(11,11)]
        public void EveryCellOnce(int width, int height)
        {
            var cells = ShapeValidator.RingOrder(-1,width-2,-2,height-3,AmbushStartingCorner.TOP_RIGHT,true).ToList();
            Assert.AreEqual(width * height, cells.Count);
            Assert.AreEqual(cells.Count, cells.Distinct().Count());
        }

        [TestCase("../X./XR", true, true)]
        [TestCase("../X./X.", false, true)]
        [TestCase("../X./X.", true, false)]
        [TestCase(".X/X./X.", false, false)]
        [TestCase("RR/XR/XR", false, true)]
        public void Reflection(string board, bool ruins, bool expected)
        {
            var validator = new ShapeValidator(CreateGrid(board), null);
            var shape = new GameObject("L");
            shape.transform.SetParent(root.transform);
            foreach (var offset in new[] { Vector3.zero, Vector3.up, Vector3.up * 2, Vector3.right })
            {
                var cell = new GameObject().transform;
                cell.SetParent(shape.transform);
                cell.localPosition = offset * 1.05f;
            }
            Assert.IsFalse(validator.CanFitShape(new[] { shape }, ruins, false));
            Assert.AreEqual(expected, validator.CanFitShape(new[] { shape }, ruins));
        }

        [TestCase(0), TestCase(1), TestCase(2), TestCase(3)]
        public void AmbushPool(int index)
        {
            var original = Enumerable.Range(0,4).Select(_ => ScriptableObject.CreateInstance<AmbushCard>()).ToArray();
            var pool = original.ToList();
            try
            {
                var cards = new List<DiscoveryCard>();
                for (int i = 0; i < 4; i++)
                {
                    cards = DeckManager.PrepareSeason(new DiscoveryCard[0], cards, pool, (min,max) =>
                    {
                        Assert.AreEqual(0, min);
                        Assert.AreEqual(4 - i, max);
                        return i == 0 ? index : max - 1;
                    });
                    Assert.AreEqual(original[index], cards.First());
                    Assert.AreEqual(i + 1, cards.Distinct().Count());
                }
                cards.RemoveAt(0);
                var remaining = DeckManager.PrepareSeason(new DiscoveryCard[0], cards, pool, null);
                CollectionAssert.AreEqual(cards, remaining);
            }
            finally
            {
                foreach (var card in original) Object.DestroyImmediate(card);
            }
        }
    }
}
