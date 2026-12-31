using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    // Temporary characterization harness. Keep ShapeBaseline after retiring these prefab checks.
    public class LegacyShapeTests : BoardTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        [TestCase(""), TestCase("R"), TestCase("RR"), TestCase("RRR")]
        [TestCase("F"), TestCase("FR"), TestCase("FRR"), TestCase("FRRR"), TestCase("RF")]
        public void CapturePrefabTransforms(string keys)
        {
            root = new GameObject("Legacy");
            root.SetActive(false);
            foreach (var name in ShapeBaseline.Sources.Keys)
            {
                var layout = ShapeBaseline.Sources[name];
                var pose = new Kartografowie.Shapes.ShapePose(new Vector2Int(3, 5));
                foreach (char key in keys) pose = key == 'R' ? pose.Rotate() : pose.Flip();
                var actual = Kartografowie.Shapes.ShapeGeometry.Place(layout, Vector2Int.zero, pose);
                CollectionAssert.AreEqual(ShapeBaseline.Expected(name, keys, pose.Position), actual, name + " " + keys);
            }
        }

        [TestCase("BugbearAssault"), TestCase("GnollRaid"), TestCase("GoblinAttack"), TestCase("KoboldCharge")]
        public void FirstAmbushOnEmptyBoard(string name)
        {
            var card = AssetDatabase.LoadAssetAtPath<AmbushCard>($"Assets/Data/Cards/{name}.asset");
            var validator = new ShapeValidator(CreateGrid(string.Join("/", Enumerable.Repeat("...........", 11))), null);
            var type = typeof(ShapeValidator);
            var shape = card.Options[0].Definition;
            var positions = Kartografowie.Shapes.ShapeGeometry.Place(shape.Cells, shape.Pivot, default);
            var args = new object[] { positions, null, null };
            foreach (var point in ShapeValidator.RingOrder(0, 10, 0, 10, card.startingCorner, card.clockwiseCheck))
            {
                args[1] = point;
                if (!(bool)type.GetMethod("TryFit", Private).Invoke(validator, args)) continue;
                CollectionAssert.AreEqual(ShapeBaseline.Ambushes[name], (Vector2Int[])args[2]);
                return;
            }
            Assert.Fail("No legal ambush");
        }
    }
}
