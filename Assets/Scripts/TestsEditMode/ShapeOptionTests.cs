using System.Linq;
using Kartografowie.Cards;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public class ShapeOptionTests
    {
        [Test]
        public void CardsKeepOrderedShapesAndCoinFlags()
        {
            var cards = AssetDatabase.FindAssets("t:DiscoveryCard", new[] { "Assets/Data/Cards" })
                .Select(g => AssetDatabase.LoadAssetAtPath<DiscoveryCard>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            Assert.AreEqual(16, cards.Length);
            CollectionAssert.IsEmpty(OptionValidation.Errors(cards));
            foreach (var card in cards)
            {
                Assert.AreEqual(card.availableShapes.Length, card.Options.Length, card.CardId);
                for (int i = 0; i < card.Options.Length; i++)
                {
                    var legacy = card.availableShapes[i];
                    string label = $"{card.CardId}[{i}]";
                    Assert.AreEqual(ShapeMappingTests.Ids[legacy.name], card.Options[i].Definition.ShapeId, label);
                    Assert.AreEqual(legacy.GetComponent<Shape>().IsBonusShape, card.Options[i].GrantsCoin, label);
                }
            }
        }

        [Test]
        public void IndependentRewardsSurviveReordering()
        {
            var card = ScriptableObject.CreateInstance<DiscoveryCard>();
            try
            {
                var definition = AssetDatabase.LoadAssetAtPath<ShapeDefinition>(
                    AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("t:ShapeDefinition")[0]));
                var paid = new ShapeOption(definition, true);
                card.Options = new[] { paid, new ShapeOption(definition) };
                System.Array.Reverse(card.Options);
                string json = EditorJsonUtility.ToJson(card);
                EditorJsonUtility.FromJsonOverwrite(json, card);
                Assert.AreEqual(paid.OptionId, card.Options[1].OptionId);
                Assert.IsTrue(card.Options[1].GrantsCoin);
                Assert.IsFalse(card.Options[0].GrantsCoin);
                CollectionAssert.IsEmpty(OptionValidation.Errors(new[] { card }));
                card.Options[0] = card.Options[1];
                Assert.IsTrue(OptionValidation.Errors(new[] { card }).Any());
            }
            finally { Object.DestroyImmediate(card); }
        }
    }
}
