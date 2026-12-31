using System.Linq;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ShapePoseTests
    {
        [Test]
        public void RotatedLAtCursor()
        {
            var cells = new[] { Vector2Int.zero, Vector2Int.right, Vector2Int.up, Vector2Int.up * 2 };
            var pose = new ShapePose(new Vector2Int(4, 7)).Rotate();
            CollectionAssert.AreEqual(new[] { new Vector2Int(4,7), new Vector2Int(4,8),
                new Vector2Int(3,7), new Vector2Int(2,7) }, cells.Select(c => pose.Map(c, Vector2Int.zero)));
        }

        [Test]
        public void RoundTripsWithOffCenterPivot()
        {
            var pivot = new Vector2Int(-2, 1);
            var cell = new Vector2Int(-1, 3);
            var pose = new ShapePose(new Vector2Int(3, -2), 1, true);
            Assert.AreEqual(pose, pose.Rotate().Rotate().Rotate().Rotate());
            Assert.AreEqual(pose, pose.Flip().Flip());
            Assert.AreEqual(pose, pose.Rotate().Rotate(true));
            Assert.AreEqual(pose.Position, pose.Map(pivot, pivot));
            Assert.AreNotEqual(pose.Rotate().Flip().Map(cell, pivot), pose.Flip().Rotate().Map(cell, pivot));
        }
    }
}
