using System;
using System.Linq;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    // One-time preflight. Compare in world units before rounding to the logical grid.
    public class ShapeMigrationTests
    {
        private const double Tolerance = 0.00001;

        private static int Offset(double position)
        {
            var n = (int)Math.Round(position / 1.05);
            if (Math.Abs(position - n * 1.05) > Tolerance)
                throw new ArgumentOutOfRangeException(nameof(position));
            return n;
        }

        [Test]
        public void ToleranceIncludesBoundary()
        {
            Assert.AreEqual(0, Offset(Tolerance));
            Assert.AreEqual(-1, Offset(-1.0499999));
            Assert.Throws<ArgumentOutOfRangeException>(() => Offset(-Tolerance * 1.001));
            Assert.Throws<ArgumentOutOfRangeException>(() => Offset(1.34));
        }

        [Test]
        public void SourceOffsetsAndRewardsAreUnambiguous()
        {
            var bonuses = new[] { "Shape_L_Small", "Shape_Three_Stack", "Shape_Two_Diagonal", "Shape_Two_Stack" };
            foreach (var source in ShapeBaseline.Sources)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/DrawingShapes/{source.Key}.prefab");
                var cells = prefab.transform.Cast<Transform>().Select(t =>
                    new Vector2Int(Offset(t.localPosition.x), Offset(t.localPosition.y))).ToArray();
                CollectionAssert.AreEqual(source.Value, cells, source.Key);
                Assert.AreEqual(bonuses.Contains(source.Key), prefab.GetComponent<Shape>().IsBonusShape, source.Key);
            }
        }
    }
}
