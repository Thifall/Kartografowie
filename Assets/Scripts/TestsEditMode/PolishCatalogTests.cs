using System.Collections.Generic;
using Kartografowie.Cards;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    public sealed class PolishCatalogTests
    {
        // Independent inventory so deleting a table row also fails the test.
        private static readonly string[] RequiredKeys =
        {
            "actions.back",
            "actions.cancel",
            "actions.confirm",
            "actions.continue",
            "actions.draw_card",
            "actions.draw_next",
            "actions.exit",
            "actions.flip",
            "actions.flip_shortcut",
            "actions.menu",
            "actions.new_game",
            "actions.play",
            "actions.return_to_summary",
            "actions.review_map",
            "actions.rotate",
            "actions.rotate_shortcut",
            "actions.select_shape",
            "actions.select_terrain",
            "actions.settings",
            "actions.show_score",
            "actions.start_season",
            "actions.tutorial",
            "cards.bugbear_assault",
            "cards.city",
            "cards.farmland",
            "cards.farmstead",
            "cards.fishing_village",
            "cards.forgotten_forest",
            "cards.gnoll_raid",
            "cards.goblin_attack",
            "cards.great_river",
            "cards.kobold_charge",
            "cards.orchard",
            "cards.rift",
            "cards.ruins",
            "cards.treetop_settlement",
            "cards.village_stream",
            "cards.wetlands",
            "game.ambush",
            "game.automatic",
            "game.click",
            "game.cost",
            "game.cover",
            "game.cover_detail",
            "game.deck",
            "game.deck_title",
            "game.edicts",
            "game.empty",
            "game.end",
            "game.explore",
            "game.forced",
            "game.history",
            "game.limit",
            "game.classic",
            "game.assisted",
            "game.assist_hint",
            "game.classic_hint",
            "score.rows",
            "score.columns",
            "score.diagonals",
            "score.groups",
            "score.cells",
            "score.card_coins",
            "score.mountain_coins",
            "score.penalty_cells",
            "score.square",
            "score.no_hits",
            "score.no_coins",
            "score.no_penalty",
            "game.points",
            "game.progress",
            "game.rating",
            "game.result",
            "game.ruins",
            "game.score",
            "game.scores",
            "game.solo",
            "game.sum",
            "game.summary",
            "game.total",
            "scoring.borderlands",
            "scoring.borderlands.description",
            "scoring.coins",
            "scoring.coins.description",
            "scoring.colony",
            "scoring.colony.description",
            "scoring.fertile_plains",
            "scoring.fertile_plains.description",
            "scoring.field_pond",
            "scoring.field_pond.description",
            "scoring.forest_tower",
            "scoring.forest_tower.description",
            "scoring.forest_watch",
            "scoring.forest_watch.description",
            "scoring.fortifications",
            "scoring.fortifications.description",
            "scoring.golden_granary",
            "scoring.golden_granary.description",
            "scoring.great_city",
            "scoring.great_city.description",
            "scoring.grove",
            "scoring.grove.description",
            "scoring.hideouts",
            "scoring.hideouts.description",
            "scoring.lost_lands",
            "scoring.lost_lands.description",
            "scoring.mage_valley",
            "scoring.mage_valley.description",
            "scoring.monsters",
            "scoring.monsters.description",
            "scoring.mountain_wilds",
            "scoring.mountain_wilds.description",
            "scoring.trade_route",
            "scoring.trade_route.description",
            "scoring.wide_shore",
            "scoring.wide_shore.description",
            "seasons.autumn",
            "seasons.autumn.object",
            "seasons.spring",
            "seasons.spring.object",
            "seasons.summer",
            "seasons.summer.object",
            "seasons.winter",
            "seasons.winter.object",
            "solo.rank_0",
            "solo.rank_1",
            "solo.rank_2",
            "solo.rank_3",
            "solo.rank_4",
            "solo.rank_5",
            "solo.rank_6",
            "solo.rank_7",
            "solo.rank_8",
            "terrain.any",
            "terrain.empty",
            "terrain.field",
            "terrain.forest",
            "terrain.monster",
            "terrain.mountain",
            "terrain.ruins",
            "terrain.village",
            "terrain.wasteland",
            "terrain.water",
            "tutorial.done",
            "tutorial.draw",
            "tutorial.finish",
            "tutorial.instructions",
            "tutorial.intro",
            "tutorial.next",
            "tutorial.welcome",
        };

        [Test]
        public void EveryRequiredKeyHasPolishText()
        {
            foreach (var key in RequiredKeys)
            {
                var value = GameText.Get(key);
                Assert.IsFalse(string.IsNullOrWhiteSpace(value), key);
                Assert.AreNotEqual(key, value);
            }
            Assert.Throws<KeyNotFoundException>(() => GameText.Get("test.missing"));
        }

        [Test]
        public void CardIdentifiersAreUniqueAndIndependentOfFileNames()
        {
            var ids = new HashSet<string>();
            foreach (var guid in AssetDatabase.FindAssets("t:DiscoveryCard", new[] { "Assets/Data/Cards" }))
            {
                var source = AssetDatabase.LoadAssetAtPath<DiscoveryCard>(AssetDatabase.GUIDToAssetPath(guid));
                var copy = Object.Instantiate(source);
                try
                {
                    copy.name = "Renamed";
                    Assert.IsTrue(ids.Add(copy.CardId), copy.CardId);
                    Assert.AreEqual(source.CardName, copy.CardName);
                    Assert.AreNotEqual(copy.name, copy.CardName);
                }
                finally { Object.DestroyImmediate(copy); }
            }
            Assert.AreEqual(16, ids.Count);
        }

        [Test]
        public void PolishCountersAndSeasonForms()
        {
            Assert.AreEqual("Wynik solo: -12", GameText.Format("game.rating", -12));
            Assert.AreEqual("POSTĘP PORY ROKU: 7/8", GameText.Format("game.progress", 7, 8));
            var forms = new[] { "wiosnę", "lato", "jesień", "zimę" };
            for (int i = 0; i < forms.Length; i++)
                Assert.AreEqual("Rozpocznij " + forms[i],
                    GameText.Format("actions.start_season", GameText.Season(i, true)));
        }
    }
}
