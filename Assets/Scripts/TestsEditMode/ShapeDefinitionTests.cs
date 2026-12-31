using System;
using System.Collections.Generic;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ShapeDefinitionTests
    {
        [Test]
        public void AssetKeepsIdentityAndOrderedCellsAfterRename()
        {
            string folder = "Assets/ShapeTest" + Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets", folder.Substring(7));
            try
            {
                var a = ScriptableObject.CreateInstance<ShapeDefinition>();
                var b = ScriptableObject.CreateInstance<ShapeDefinition>();
                AssetDatabase.CreateAsset(a, folder + "/A.asset");
                AssetDatabase.CreateAsset(b, folder + "/B.asset");
                var points = new[] { Vector2Int.right, Vector2Int.left, new Vector2Int(-1, 1) };
                var serialized = new SerializedObject(a);
                var cells = serialized.FindProperty("cells");
                cells.arraySize = points.Length;
                for (int i = 0; i < points.Length; i++)
                    cells.GetArrayElementAtIndex(i).vector2IntValue = points[i];
                serialized.FindProperty("pivot").vector2IntValue = Vector2Int.up;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssetIfDirty(a);
                string id = a.ShapeId;
                Assert.IsNotEmpty(id);
                Assert.IsNotEmpty(b.ShapeId);
                Assert.AreNotEqual(id, b.ShapeId);
                Assert.IsEmpty(AssetDatabase.RenameAsset(folder + "/A.asset", "Renamed"));
                Resources.UnloadAsset(a);
                var saved = AssetDatabase.LoadAssetAtPath<ShapeDefinition>(folder + "/Renamed.asset");
                Assert.AreEqual(id, saved.ShapeId);
                Assert.AreEqual(Vector2Int.up, saved.Pivot);
                CollectionAssert.AreEqual(points, saved.Cells);
                Assert.Throws<NotSupportedException>(() => ((IList<Vector2Int>)saved.Cells)[0] = Vector2Int.zero);
            }
            finally { AssetDatabase.DeleteAsset(folder); }
        }
    }
}
