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
