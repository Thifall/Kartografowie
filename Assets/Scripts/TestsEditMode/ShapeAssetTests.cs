using System.Linq;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ShapeAssetTests
    {
        [Test]
        public void ProductionAssetsMatchEverySource()
        {
            var definitions = AssetDatabase.FindAssets("t:ShapeDefinition", new[] { "Assets/Data/Shapes" })
                .Select(g => AssetDatabase.LoadAssetAtPath<ShapeDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            CollectionAssert.IsEmpty(ShapeValidation.Errors(definitions));
            var index = definitions.ToDictionary(d => d.ShapeId);
            CollectionAssert.AreEquivalent(ShapeMappingTests.Ids.Values.Distinct(), index.Keys);
            foreach (var item in ShapeMappingTests.Ids)
            {
                var definition = index[item.Value];
                Assert.AreEqual(Vector2Int.zero, definition.Pivot, item.Key);
                CollectionAssert.AreEqual(ShapeBaseline.Sources[item.Key], definition.Cells, item.Key);
            }
        }
    }
}
