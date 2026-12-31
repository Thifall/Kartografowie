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
            // Frozen from the pre-migration inventory. A plus denotes a card reward.
            var expected = new System.Collections.Generic.Dictionary<string, string>
            {
                ["BugbearAssault"] = "Shape_double_two_stack_split",
                ["City"] = "Shape_L_Small+,Shape_Clump",
                ["Farmland"] = "Shape_Two_Stack+,Shape_Cross",
                ["Farmstead"] = "Shape_Threeway_Short",
                ["FishingVillage"] = "Shape_Four_Stack",
                ["ForgottenForest"] = "Shape_Two_Diagonal+,Shape_Z",
                ["GnollRaid"] = "Shape_U",
                ["GoblinAttack"] = "Shape_Three_Diagonal",
                ["GreatRiver"] = "Shape_Three_Stack+,Shape_Squigly",
                ["KoboldCharge"] = "Shape_Threeway_Short_Enemy",
                ["Orchard"] = "Shape_L",
                ["Rift"] = "Shape_Single",
                ["Ruins"] = "",
                ["TreetopSettlement"] = "Shape_Z_Extended",
                ["VillageStream"] = "Shape_L_Extended",
                ["Wetlands"] = "Shape_Threeway_Extended",
            };
            CollectionAssert.AreEquivalent(expected.Keys, cards.Select(card => card.name));
            foreach (var card in cards)
            {
                var sources = expected[card.name].Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries);
                Assert.AreEqual(sources.Length, card.Options.Length, card.CardId);
                for (int i = 0; i < sources.Length; i++)
                {
                    Assert.AreEqual(ShapeMappingTests.Ids[sources[i].TrimEnd('+')], card.Options[i].Definition.ShapeId, card.name);
                    Assert.AreEqual(sources[i].EndsWith("+"), card.Options[i].GrantsCoin, card.name);
                }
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
