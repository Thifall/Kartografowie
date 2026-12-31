using System.Collections.Generic;
using System.Linq;
using Kartografowie.Cards;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ShapeInventoryTests
    {
        [Test]
        public void EverySourceHasAnOrderedFootprintAndACardReference()
        {
            var sources = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/DrawingShapes" })
                .Select(id => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(id))).ToArray();
            Assert.AreEqual(19, sources.Length);
            var referenced = new HashSet<GameObject>();
            var cards = AssetDatabase.FindAssets("t:DiscoveryCard", new[] { "Assets/Data/Cards" });
            Assert.AreEqual(16, cards.Length);
            foreach (var id in cards)
            {
                var card = AssetDatabase.LoadAssetAtPath<DiscoveryCard>(AssetDatabase.GUIDToAssetPath(id));
                for (int i = 0; i < card.availableShapes.Length; i++)
                {
                    var source = card.availableShapes[i];
                    referenced.Add(source);
                    Assert.AreEqual(source.GetComponent<Shape>().Icon, card.ShapeIcons[i], card.name);
                }
            }
            CollectionAssert.AreEquivalent(sources, referenced);
            foreach (var source in sources)
            {
                var positions = source.transform.Cast<Transform>().Select(c => c.localPosition).ToArray();
                Assert.IsNotEmpty(positions, source.name);
                CollectionAssert.AllItemsAreUnique(positions, source.name);
                Assert.AreEqual(positions.Length + 1, source.GetComponentsInChildren<Transform>().Length, source.name);
            }
        }
    }
}
