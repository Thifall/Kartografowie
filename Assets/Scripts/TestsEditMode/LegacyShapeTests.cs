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
    public class LegacyShapeTests : BoardTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        [TestCase(""), TestCase("R"), TestCase("RR"), TestCase("RRR")]
        [TestCase("F"), TestCase("FR"), TestCase("FRR"), TestCase("FRRR"), TestCase("RF")]
        public void TransformsMatchRecordedLayouts(string keys)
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

        [TestCase("A"), TestCase("B")]
        public void FirstAmbushMatchesPrintedOffsetsOnBothMaps(string variant)
        {
            var map = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/MapElements/Variant_{variant}.prefab");
            var cells = map.GetComponentsInChildren<Kartografowie.Assets.Scripts.Grid.Runtime.GridCell>(true);
            Assert.AreEqual(121, cells.Length);
            var origin = new Vector2(cells.Min(c => c.transform.position.x), cells.Min(c => c.transform.position.y));
            var board = Enumerable.Repeat('.', 121).ToArray();
            foreach (var cell in cells)
            {
                var point = Vector2Int.RoundToInt(((Vector2)cell.transform.position - origin) / 1.05f);
                var terrain = new SerializedObject(cell).FindProperty("_cellConfig.InitialCellType").intValue;
                if (terrain != 0) board[point.x + point.y * 11] = 'X';
            }
            Assert.AreEqual(variant == "A" ? 5 : 12, board.Count(c => c == 'X'));
            var grid = CreateGrid(string.Join("/", Enumerable.Range(0, 11).Select(y => new string(board, y * 11, 11))));
            var validator = new ShapeValidator(grid, null);
            foreach (var pair in ShapeBaseline.Ambushes)
            {
                var card = AssetDatabase.LoadAssetAtPath<AmbushCard>($"Assets/Data/Cards/{pair.Key}.asset");
                var order = ShapeValidator.RingOrder(0, 10, 0, 10, card.startingCorner, card.clockwiseCheck).ToArray();
                var expected = (from anchor in order
                                from pivot in pair.Value
                                let placement = pair.Value.Select(p => anchor + (p - pivot)).ToArray()
                                where placement.All(p => !grid.IsSquareRestricted(p))
                                select placement).First();
                var shape = card.Options[0].Definition;
                var args = new object[] { Kartografowie.Shapes.ShapeGeometry.Place(shape.Cells, shape.Pivot, default), null, null };
                var fit = typeof(ShapeValidator).GetMethod("TryFit", Private);
                Assert.IsTrue(order.Any(point =>
                {
                    args[1] = point;
                    return (bool)fit.Invoke(validator, args);
                }));
                CollectionAssert.AreEqual(expected, (Vector2Int[])args[2], pair.Key);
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
