using System.Linq;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.Cards.UI;
using Kartografowie.General;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class BindingTests
    {
        private const string ViewPath = "Assets/Prefabs/cards/CurrentCard.prefab";

        [Test]
        public void AllCardsHaveMatchingIconsAndDistinctOptions()
        {
            var view = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPath).GetComponent<CardUI>();
            var paths = AssetDatabase.FindAssets("t:DiscoveryCard", new[] {"Assets/Data/Cards"})
                .Select(AssetDatabase.GUIDToAssetPath).ToArray();
            Assert.AreEqual(16, paths.Length);
            foreach (var path in paths)
            {
                var card = AssetDatabase.LoadAssetAtPath<DiscoveryCard>(path);
                if (card.IsRuins)
                {
                    Assert.IsEmpty(card.availableShapes, path);
                    continue;
                }
                Assert.IsNotEmpty(card.availableShapes, path);
                Assert.AreEqual(card.availableShapes.Length, card.ShapeIcons.Length, path);
                Assert.LessOrEqual(card.availableShapes.Length, view.shapeButtons.Length, path);
                CollectionAssert.AllItemsAreUnique(card.availableShapes, path);
                CollectionAssert.AllItemsAreUnique(card.availableTerrains, path);
                Assert.IsNotEmpty(card.availableTerrains, path);
                foreach (var terrain in card.availableTerrains)
                    Assert.IsTrue(view.TerrainBindings.Any(b => b.terrain == terrain), $"{path} {terrain}");
                for (int i=0; i<card.availableShapes.Length; i++)
                {
                    string location = $"{path} availableShapes[{i}]";
                    Assert.IsNotNull(card.availableShapes[i], location);
                    var shape = card.availableShapes[i].GetComponent<Shape>();
                    Assert.IsNotNull(shape, location);
                    Assert.IsNotNull(shape.Icon, location);
                    Assert.AreEqual(shape.Icon, card.ShapeIcons[i], location);
                }
            }
        }

        [Test]
        public void EachTerrainHasExactlyOneDistinctButton()
        {
            var view = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPath).GetComponent<CardUI>();
            CollectionAssert.AreEquivalent(new[] {CellType.Forest, CellType.Village, CellType.Field, CellType.Water, CellType.Monster},
                view.TerrainBindings.Select(x => x.terrain), ViewPath);
            var buttons = view.TerrainBindings.Select(x => x.button).Concat(view.shapeButtons).ToArray();
            CollectionAssert.AllItemsAreUnique(buttons, ViewPath);
            CollectionAssert.AllItemsAreNotNull(buttons, ViewPath);
        }

        [TestCase("Basic Single Player")]
        [TestCase("TutorialScene")]
        public void SceneHasPreviewAndSingleSquare(string name)
        {
            var path = $"Assets/Scenes/{name}.unity";
            var scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = scene.GetRootGameObjects();
                var decks = roots.SelectMany(r => r.GetComponentsInChildren<DeckManager>(true)).ToArray();
                var selectors = roots.SelectMany(r => r.GetComponentsInChildren<ShapeSelector>(true)).ToArray();
                Assert.AreEqual(1, decks.Length, path);
                Assert.AreEqual(1, selectors.Length, path);
                var preview = new SerializedObject(decks[0]).FindProperty("preview").objectReferenceValue as ShapePreview;
                Assert.IsNotNull(preview, path + " preview");
                Assert.AreEqual(scene, preview.gameObject.scene);
                var single = selectors[0].SingleSquare;
                Assert.IsNotNull(single, path + " singleSquare");
                Assert.AreEqual(1, single.transform.childCount, path);
                Assert.IsFalse(single.GetComponent<Shape>().IsBonusShape, path);
                Assert.NotNull(single.GetComponent<Shape>().Icon, path);
                Assert.AreEqual(4, roots.SelectMany(r => r.GetComponentsInChildren<Kartografowie.Assets.Scripts.Scoring.UI.ScoreUpdater>(true))
                    .Count(p => PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(p) ==
                        "Assets/Prefabs/SeasonScorePanel.prefab"), path);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
