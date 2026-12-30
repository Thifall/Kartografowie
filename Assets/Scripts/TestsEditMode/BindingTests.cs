using System.Linq;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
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


        [Test]
        public void DeskControlsShareTheirPrefabSources()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Gameplay.unity");
            try
            {
                var desk = scene.GetRootGameObjects().SelectMany(r =>
                    r.GetComponentsInChildren<Kartografowie.Assets.Scripts.Scoring.UI.GameplayCoordinator>(true)).Single();
                var data = new SerializedObject(desk);
                void Source(SerializedProperty field, string name)
                {
                    var item = (Component)field.objectReferenceValue;
                    Assert.AreEqual($"Assets/Prefabs/Desk/{name}.prefab",
                        PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(item), field.propertyPath);
                }
                foreach (var key in new[] { "action", "rotate", "flip", "menu" })
                    Source(data.FindProperty(key is "action" or "rotate" or "flip" ? "actions." + key : key), "DeskButton");
                for (int i = 0; i < 4; i++)
                    Source(data.FindProperty("edicts").GetArrayElementAtIndex(i), "EdictCard");
                var season = new SerializedObject(data.FindProperty("seasonDialog").objectReferenceValue);
                Source(season.FindProperty("advance"), "DeskButton");
                Source(season.FindProperty("review"), "DeskButton");
                for (int i = 0; i < 4; i++)
                    Source(season.FindProperty("rows").GetArrayElementAtIndex(i), "ScoreRow");
                Source(new SerializedObject(data.FindProperty("header").objectReferenceValue).FindProperty("fill"), "SeasonProgress");
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        [Test]
        public void IncorrectLessonCardReportsTheFailingStep()
        {
            var scenario = Object.Instantiate(AssetDatabase.LoadAssetAtPath<TutorialScenario>("Assets/Data/FirstDraw.asset"));
            try
            {
                scenario.ValidateDraw();
                var data = new SerializedObject(scenario);
                data.FindProperty("_expectedFirstCard").stringValue = "wrong_id";
                data.ApplyModifiedPropertiesWithoutUndo();
                var error = Assert.Throws<System.InvalidOperationException>(scenario.ValidateDraw);
                StringAssert.Contains("DrawFirstCard", error.Message);
                StringAssert.Contains("wrong_id", error.Message);
            }
            finally { Object.DestroyImmediate(scenario); }
        }

        [Test]
        public void SoloDeskIsSavedAndBoundBeforePlay()
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Gameplay.unity");
            try
            {
                var desk = scene.GetRootGameObjects().SelectMany(r =>
                    r.GetComponentsInChildren<Kartografowie.Assets.Scripts.Scoring.UI.GameplayCoordinator>(true)).Single();
                var data = new SerializedObject(desk);
                var root = (RectTransform)data.FindProperty("root").objectReferenceValue;
                Assert.IsTrue(root.gameObject.activeSelf);
                var roots = scene.GetRootGameObjects();
                foreach (var name in new[] { "GameplayCanvas", "GameplaySession", "Board" })
                    Assert.AreEqual(1, roots.Count(r => r.name == name));
                Assert.AreEqual(1, roots.SelectMany(r => r.GetComponentsInChildren<Canvas>(true)).Count());
                var overlay = (Component)data.FindProperty("tutorial").objectReferenceValue;
                Assert.IsFalse(overlay.gameObject.activeSelf);
                Assert.IsTrue(overlay.transform.IsChildOf(root));
                Assert.AreEqual("Assets/Prefabs/Desk/TutorialOverlay.prefab",
                    PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(overlay));
                Assert.AreEqual(scene, root.gameObject.scene);
                Assert.IsTrue(((GameObject)data.FindProperty("mapPreview").objectReferenceValue).activeSelf);
                Assert.IsTrue(((GameObject)data.FindProperty("exploration.drawPanel").objectReferenceValue).activeSelf);
                foreach (var key in new[] { "seasonDialog", "soloDialog" })
                {
                    var dialog = (Component)data.FindProperty(key).objectReferenceValue;
                    Assert.IsFalse(dialog.gameObject.activeSelf);
                    Assert.IsTrue(dialog.GetComponent<UnityEngine.UI.Image>().raycastTarget);
                    Assert.AreEqual($"Assets/Prefabs/Desk/{dialog.GetType().Name}.prefab",
                        PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(dialog));
                }
                Assert.AreEqual(4, data.FindProperty("edicts").arraySize);
                Assert.AreEqual(5, new SerializedObject(data.FindProperty("scoreBar").objectReferenceValue).FindProperty("totals").arraySize);
                var field = data.GetIterator();
                while (field.NextVisible(true))
                    if (field.propertyType == SerializedPropertyType.ObjectReference)
                        Assert.IsTrue(field.objectReferenceValue != null, field.propertyPath);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        [Test]
        public void AllCardsHaveMatchingIconsAndDistinctOptions()
        {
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
                CollectionAssert.AllItemsAreUnique(card.availableShapes, path);
                CollectionAssert.AllItemsAreUnique(card.availableTerrains, path);
                Assert.IsNotEmpty(card.availableTerrains, path);
                foreach (var terrain in card.availableTerrains)
                    Assert.IsTrue(Generals.CellTypeIcons.ContainsKey(terrain), $"{path} {terrain}");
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
        public void EachTerrainHasAnIconForItsOption()
        {
            CollectionAssert.AreEquivalent(new[] {CellType.Forest, CellType.Village, CellType.Field, CellType.Water, CellType.Monster},
                Generals.CellTypeIcons.Keys);
            CollectionAssert.AllItemsAreNotNull(Generals.CellTypeIcons.Values);
            CollectionAssert.AllItemsAreUnique(Generals.CellTypeIcons.Values);
        }

        [TestCase("Gameplay")]
        public void SceneHasPreviewAndSingleSquare(string name)
        {
            var path = $"Assets/Scenes/{name}.unity";
            var scene = EditorSceneManager.OpenPreviewScene(path);
            try
            {
                var roots = scene.GetRootGameObjects();
                Assert.IsFalse(roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                    .Any(t => t.name == "GameplayBindings"));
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
                Assert.AreEqual(4, roots.SelectMany(r => r.GetComponentsInChildren<Kartografowie.Assets.Scripts.Scoring.UI.EdictCard>(true))
                    .Count(p => PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(p) ==
                        "Assets/Prefabs/Desk/EdictCard.prefab"), path);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
