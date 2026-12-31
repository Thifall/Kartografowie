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
            var preview = root.AddComponent<ShapePreview>();
            typeof(ShapePreview).GetField("_shapeUsed", Private).SetValue(preview, false);
            var cursor = new Vector2Int(0, 10);
            foreach (var name in ShapeBaseline.Sources.Keys)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/DrawingShapes/{name}.prefab");
                var ghost = Object.Instantiate(prefab, root.transform);
                // The preview itself stays inactive. Its ghost must have active children.
                ghost.transform.SetParent(null);
                try
                {
                    typeof(ShapePreview).GetField("_currentGhostShape", Private).SetValue(preview, ghost);
                    ghost.transform.position = (Vector2)cursor * 1.05f;
                    foreach (char key in keys)
                        if (key == 'R') preview.RotateShape(); else preview.FlipShape();
                    var actual = ghost.transform.Cast<Transform>()
                        .Select(t => Vector2Int.RoundToInt((Vector2)t.position / 1.05f));
                    CollectionAssert.AreEqual(ShapeBaseline.Expected(name, keys, cursor), actual, name + " " + keys);
                }
                finally { Object.DestroyImmediate(ghost); }
            }
        }

        [TestCase("BugbearAssault"), TestCase("GnollRaid"), TestCase("GoblinAttack"), TestCase("KoboldCharge")]
        public void FirstAmbushOnEmptyBoard(string name)
        {
            var card = AssetDatabase.LoadAssetAtPath<AmbushCard>($"Assets/Data/Cards/{name}.asset");
            var validator = new ShapeValidator(CreateGrid(string.Join("/", Enumerable.Repeat("...........", 11))), null);
            var type = typeof(ShapeValidator);
            var positions = (IEnumerable<Vector2Int[]>)type.GetMethod("Orientations", Private)
                .Invoke(validator, new object[] { card.Options[0].Definition, false });
            var args = new object[] { positions.First(), null, null };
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
