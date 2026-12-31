using System.Linq;
using System.Reflection;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ShapeValidationTests
    {
        [TestCase("", "missing ID")]
        [TestCase("unique", "empty footprint")]
        [TestCase("twice", "duplicate ID")]
        [TestCase("overlap", "duplicate cell")]
        [TestCase("split", null)]
        public void ValidateWithoutEditing(string id, string error)
        {
            var shape = ScriptableObject.CreateInstance<ShapeDefinition>();
            try
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
                typeof(ShapeDefinition).GetField("shapeId", flags).SetValue(shape, id);
                var cells = id == "unique" ? new Vector2Int[0] :
                    new[] { Vector2Int.left, id == "overlap" ? Vector2Int.left : Vector2Int.right };
                typeof(ShapeDefinition).GetField("cells", flags).SetValue(shape, cells);
                var before = cells.ToArray();
                var catalog = id == "twice" ? new[] { shape, shape } : new[] { shape };
                var errors = ShapeValidation.Errors(catalog).ToArray();
                if (error == null) Assert.IsEmpty(errors);
                else StringAssert.Contains(error, errors.Single());
                CollectionAssert.AreEqual(before, shape.Cells);
                Assert.AreEqual(id, shape.ShapeId);
            }
            finally { Object.DestroyImmediate(shape); }
        }
    }
}
