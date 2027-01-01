using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        [UnityTest]
        public IEnumerator RepeatedSeedsIgnorePresentationRandomness()
        {
            var variants = new HashSet<string>();
            foreach (uint seed in new uint[] { 1, 2 })
            {
                var expected = new List<string>();
                for (int pass = 0; pass < 2; pass++)
                {
                    if (pass == 1) Random.Range(0, 100);
                    SessionConfig.Prepare(false, seed: seed);
                    yield return LoadGame();
                    Time.timeScale = 24;
                    var deck = Find<DeckManager>();
                    var grid = Find<GridManager>();
                    var score = Find<ScoreManager>();
                    var variant = Find<LayoutSetup>().Variant;
                    variants.Add(variant);
                    var trace = new List<string> { variant, string.Join(",", score.Context.Cards.Values.Select(c => c.Key)) };
                    for (int i = 0; !deck.Finished && i < 80; i++)
                    {
                        if (pass == 1) Random.Range(0, 100);
                        if (deck.Phase == TurnPhase.EndSeason) Assert.IsTrue(deck.EndSeason());
                        else
                        {
                            deck.DrawCard();
                            trace.Add(deck.CurrentCard.CardId);
                            if (deck.Phase == TurnPhase.Placement)
                                Assert.IsTrue(PlaceFirst(deck, grid, Find<ShapePreview>()));
                            if (deck.Resolving) yield return WaitForTurn(deck);
                        }
                        yield return null;
                        trace.Add($"{Snapshot(grid)}|{score.Context.TotalScore}|{score.Coins}|{SessionConfig.Rolls.Deck.State}");
                    }
                    Assert.IsTrue(deck.Finished);
                    if (pass == 0) expected = trace;
                    else CollectionAssert.AreEqual(expected, trace);
                }
            }
            Assert.AreEqual(2, variants.Count);
        }

        private static bool PlaceFirst(DeckManager deck, GridManager grid, ShapePreview preview)
        {
            foreach (var option in deck.ShapeOptions)
            {
                var move = new ShapeMove();
                move.Select(option);
                for (int pose = 0; pose < 8; pose++)
                {
                    if (pose == 4) move.Flip();
                    for (int y = 0; y < 11; y++)
                    for (int x = 0; x < 11; x++)
                    {
                        var point = new Vector2Int(x, y);
                        move.Point(point, true);
                        if (!ShapeLegality.CanPlace(grid, move, preview.RequiresRuins)) continue;
                        if (!preview.ForcedSquare) Assert.IsTrue(deck.SelectShape(option));
                        var position = grid.GetSquareByPosition(point).transform.position;
                        preview.Hover(position);
                        if (pose >= 4) preview.FlipShape();
                        for (int i = 0; i < pose % 4; i++) preview.RotateShape();
                        preview.ConfirmAt(position);
                        return true;
                    }
                    move.Rotate(false);
                }
            }
            return false;
        }
    }
}
