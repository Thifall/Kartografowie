using System;
using Kartografowie.Assets.Scripts.Scoring.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ScoringExampleTests
    {
        private ScoringExample example;
        private SerializedObject data;

        [SetUp]
        public void SetUp()
        {
            var source = AssetDatabase.LoadAssetAtPath<ScoringExample>("Assets/Data/ScoringExamples/FieldPond.asset");
            example = UnityEngine.Object.Instantiate(source);
            data = new SerializedObject(example);
        }

        [TearDown]
        public void TearDown()
        {
            data.Dispose();
            UnityEngine.Object.DestroyImmediate(example);
        }

        [Test]
        public void CatalogHasOneScoredLayoutPerRule()
        {
            var expected = new System.Collections.Generic.Dictionary<string, int>
            {
                ["scoring.field_pond"] = 3,
                ["scoring.forest_watch"] = 2,
                ["scoring.forest_tower"] = 1,
                ["scoring.grove"] = 2,
                ["scoring.mountain_wilds"] = 6,
                ["scoring.golden_granary"] = 4,
                ["scoring.mage_valley"] = 2,
                ["scoring.wide_shore"] = 3,
                ["scoring.colony"] = 8,
                ["scoring.fertile_plains"] = 3,
                ["scoring.great_city"] = 1,
                ["scoring.fortifications"] = 12,
                ["scoring.borderlands"] = 12,
                ["scoring.trade_route"] = 3,
                ["scoring.lost_lands"] = 6,
                ["scoring.hideouts"] = 1,
            };
            foreach (var id in AssetDatabase.FindAssets("t:ScoringExample", new[] { "Assets/Data/ScoringExamples" }))
            {
                var item = AssetDatabase.LoadAssetAtPath<ScoringExample>(AssetDatabase.GUIDToAssetPath(id));
                Assert.IsTrue(expected.ContainsKey(item.RuleKey), item.name);
                Assert.AreEqual(expected[item.RuleKey], item.Evaluate().Total, item.name);
                Assert.IsNotEmpty(GameText.Get(item.DescriptionKey));
                expected.Remove(item.RuleKey);
            }
            Assert.IsEmpty(expected);
        }

        [Test]
        public void CropDoesNotChangeTheScoreOrCreateMapEdges()
        {
            Assert.AreEqual(3, example.Evaluate().Total);
            data.FindProperty("cropSize").vector2IntValue = Vector2Int.one;
            data.ApplyModifiedPropertiesWithoutUndo();
            Assert.AreEqual(3, example.Evaluate().Total);
            Assert.IsFalse(example.BuildBoard().IsEdge(example.Crop.min));
            data.FindProperty("ruleKey").stringValue = "scoring.borderlands";
            data.ApplyModifiedPropertiesWithoutUndo();
            Assert.Zero(example.Evaluate().Total);
        }

        [TestCase("unknown")]
        [TestCase("duplicate")]
        [TestCase("outside")]
        public void BadDataIdentifiesItsAsset(string fault)
        {
            if (fault == "unknown") data.FindProperty("ruleKey").stringValue = "missing";
            else data.FindProperty("cells").GetArrayElementAtIndex(0).FindPropertyRelative("position")
                .vector2IntValue = fault == "duplicate" ? new Vector2Int(4, 5) : new Vector2Int(11, 0);
            data.ApplyModifiedPropertiesWithoutUndo();
            StringAssert.Contains(example.name, Assert.Throws<InvalidOperationException>(() => example.Evaluate()).Message);
        }
    }
}
