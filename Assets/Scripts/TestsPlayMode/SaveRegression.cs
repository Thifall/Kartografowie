using System.Collections;
using System.IO;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        private IEnumerator LoadCheckpoint(SessionData expected)
        {
            string json = SessionJson.Write(expected);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            Assert.AreEqual(SlotStatus.Ready, SessionConfig.Resume());
            yield return null;
            yield return ExpectScene("Gameplay");
            Assert.AreEqual(json, SessionJson.Write(Find<DeckManager>().CaptureSession()));
        }

        [UnityTest]
        public IEnumerator ResumePlacementAcrossMapsAndModes()
        {
            foreach (bool assisted in new[] { false, true })
            foreach (string map in new[] { SessionCatalog.MapA, SessionCatalog.MapB })
            {
                SessionConfig.Prepare(assisted, seed: map == SessionCatalog.MapA ? 1u : 2u);
                yield return LoadGame();
                var deck = Find<DeckManager>();
                var saved = deck.CaptureSession();
                Assert.AreEqual(map, saved.map);
                saved.phase = "AwaitingRuinsCard";
                saved.currentCard = "ruins";
                saved.drawn = new[] { "ruins" };
                saved.requiresRuins = true;
                var remaining = saved.remaining.ToList();
                remaining.Remove("ruins");
                remaining.Remove("city");
                remaining.Insert(0, "city");
                saved.remaining = remaining.ToArray();
                Assert.IsTrue(SessionConfig.LocalSlot.Write(saved));
                yield return LoadCheckpoint(saved);
                deck = Find<DeckManager>();
                deck.DrawCard();
                var preview = Find<ShapePreview>();
                Assert.IsTrue(preview.RequiresRuins);
                preview.RotateShape();
                preview.FlipShape();
                Assert.AreEqual(SlotStatus.Ready, SessionConfig.LocalSlot.Read(out var drawn));
                Assert.AreEqual("Placement", drawn.phase);
                yield return LoadCheckpoint(drawn);
                deck = Find<DeckManager>();
                preview = Find<ShapePreview>();
                Assert.IsFalse(preview.SelectedPosition.HasValue);
                Assert.AreSame(deck.CurrentCard.Options[0], preview.SelectedShape);
                Assert.IsTrue(PlaceFirst(deck, Find<GridManager>(), preview));
                yield return WaitForTurn(deck);
                Assert.AreEqual(SlotStatus.Ready, SessionConfig.LocalSlot.Read(out var placed));
                Assert.AreEqual(SessionJson.Write(deck.CaptureSession()), SessionJson.Write(placed));
            }
        }

        [UnityTest]
        public IEnumerator ForcedSquareAndTutorialKeepTheSlot()
        {
            yield return LoadGame();
            var data = Find<DeckManager>().CaptureSession();
            data.phase = "Placement";
            data.forcedSquare = true;
            data.elapsed = 1;
            data.currentCard = "city";
            data.drawn = new[] { "city" };
            data.remaining = data.remaining.Where(id => id != "city").ToArray();
            int empty = System.Array.IndexOf(data.board, "Default");
            for (int i = 0; i < data.board.Length; i++)
                if (data.board[i] == "Default" && i != empty) data.board[i] = "Forest";
            Assert.IsTrue(SessionConfig.LocalSlot.Write(data));
            yield return LoadCheckpoint(data);
            var deck = Find<DeckManager>();
            Assert.AreEqual(1, deck.ShapeOptions.Count);
            Assert.IsFalse(deck.ShapeOptions[0].GrantsCoin);
            var file = Path.Combine(slotRoot, "Saves", "session.json");
            var bytes = File.ReadAllBytes(file);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            Find<MenuNavigation>().StartTutorial();
            yield return ExpectScene("Gameplay");
            Click(GameObject.Find("Menu").GetComponent<UnityEngine.UI.Button>());
            yield return ExpectScene("MainMenu");
            CollectionAssert.AreEqual(bytes, File.ReadAllBytes(file));
        }
    }
}
