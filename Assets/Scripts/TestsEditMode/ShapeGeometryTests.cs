using System.Linq;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ShapeGeometryTests
    {
        [TestCase("Single", 1), TestCase("Cross", 1), TestCase("Four_Stack", 2)]
        [TestCase("L", 8), TestCase("Threeway_Short", 4)]
        public void CountLayoutsIgnoringTranslation(string name, int expected)
        {
            var cells = ShapeBaseline.Sources["Shape_" + name];
            Assert.AreEqual(expected, ShapeGeometry.UniqueLayouts(cells, Vector2Int.zero).Count());
        }

        [Test]
        public void TranslationDoesNotEraseCursorOffsets()
        {
            var cells = ShapeBaseline.Sources["Shape_double_two_stack_split"];
            Assert.AreEqual(new Vector2Int(3, 2), ShapeGeometry.Bounds(cells).size);
            var shifted = ShapeGeometry.Place(cells, Vector2Int.up, default);
            CollectionAssert.AreNotEqual(cells, shifted);
            Assert.AreEqual(ShapeGeometry.UniqueLayouts(cells, default).Count(),
                ShapeGeometry.UniqueLayouts(shifted, default).Count());
            CollectionAssert.DoesNotContain(cells, Vector2Int.zero);
        }

        [TestCase(""), TestCase("R"), TestCase("RR"), TestCase("RRR")]
        [TestCase("F"), TestCase("FR"), TestCase("FRR"), TestCase("FRRR"), TestCase("RF")]
        public void MatchesOriginalInputsAtCenterAndEdges(string keys)
        {
            foreach (var cursor in new[] { Vector2Int.zero, new Vector2Int(5, 5), new Vector2Int(10, 10) })
            foreach (var pair in ShapeBaseline.Sources)
            {
                var pose = new ShapePose(cursor);
                foreach (char key in keys) pose = key == 'R' ? pose.Rotate() : pose.Flip();
                CollectionAssert.AreEqual(ShapeBaseline.Expected(pair.Key, keys, cursor),
                    ShapeGeometry.Place(pair.Value, default, pose), pair.Key + " " + keys + " " + cursor);
            }
        }
    }
}
