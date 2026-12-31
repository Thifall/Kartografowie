using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using System.Linq;

namespace Kartografowie.TestsEditorMode
{
    public class ShapeViewTests
    {
        [TestCase(.75f)]
        [TestCase(1.05f)]
        public void PreviewReusesCellsAndScalesOffsets(float spacing)
        {
            var view = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ShapeView>("Assets/Prefabs/ShapeView.prefab"));
            try
            {
                var shapes = AssetDatabase.FindAssets("t:ShapeDefinition", new[] { "Assets/Data/Shapes" })
                    .Select(g => AssetDatabase.LoadAssetAtPath<ShapeDefinition>(AssetDatabase.GUIDToAssetPath(g)))
                    .OrderByDescending(shape => shape.Cells.Count).ToList();
                Assert.AreEqual(18, shapes.Count);
                var pose = new ShapePose(Vector2Int.zero, 1, true);
                foreach (var shape in shapes)
                {
                    view.Show(shape, pose, spacing, true);
                    var cells = view.GetComponentsInChildren<SpriteRenderer>();
                    Assert.AreEqual(shape.Cells.Count, cells.Length, shape.name);
                    for (int i = 0; i < cells.Length; i++)
                    {
                        Assert.AreEqual((Vector2)pose.Map(shape.Cells[i], shape.Pivot) * spacing,
                            (Vector2)cells[i].transform.localPosition);
                        Assert.AreEqual(.5f, cells[i].color.a);
                    }
                    view.Show(shape, pose, spacing, false);
                    Assert.IsTrue(cells.All(cell => cell.color == Color.red));
                }
                Assert.AreEqual(shapes.First().Cells.Count, view.transform.childCount);
            }
            finally { Object.DestroyImmediate(view.gameObject); }
        }
    }
}
