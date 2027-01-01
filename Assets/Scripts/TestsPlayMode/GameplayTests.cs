using System.Collections;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        private string slotRoot;

        [SetUp]
        public void IsolateSessionFiles()
        {
            slotRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N"));
            SessionConfig.Slot = new SessionSlot(slotRoot);
        }

        [TearDown]
        public void RemoveSessionFiles()
        {
            SessionConfig.Slot = null;
            if (System.IO.Directory.Exists(slotRoot)) System.IO.Directory.Delete(slotRoot, true);
        }

        private static T Find<T>() where T : Object => Object.FindAnyObjectByType<T>();

        private static IEnumerator LoadGame()
        {
            yield return SceneManager.LoadSceneAsync("Gameplay");
            for (int i = 0; i < 5; i++) yield return null;
            Assert.NotNull(Find<ScoreManager>().Context);
            Assert.AreEqual(121, Find<GridManager>().GetSquares(_ => true).Count);
        }

        [UnityTest]
        public IEnumerator PanelRecoversMissedScore()
        {
            yield return LoadGame();
            var manager = Find<ScoreManager>();
            var panel = Find<ScoreBar>();
            panel.gameObject.SetActive(false);
            manager.Context.SetScore(Seasons.Spring, Edicts.Coins, 17);
            panel.gameObject.SetActive(true);
            Assert.AreEqual(GameText.Season(0) + "     17", panel.Caption(0));
            Assert.AreEqual(GameText.Format("game.total", 17), panel.Caption(4));
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale = 1;
            yield return SceneManager.LoadSceneAsync("MainMenu");
        }

        [UnityTest]
        public IEnumerator SubscriptionsDoNotSurviveSceneChanges()
        {
            for (int i = 0; i < 3; i++)
            {
                yield return LoadGame();
                var channel = Find<ScoreManager>().ShapeDrawnEvent;
                yield return SceneManager.LoadSceneAsync("MainMenu");
                Assert.IsNull(channel.OnShapeDrawn);
            }
            yield return LoadGame();
            var manager = Find<ScoreManager>();
            var channelCoins = manager.OnCoinAddedEvent;
            int coins = 0;
            void Count() => coins++;
            channelCoins.OnCoinAdded += Count;
            var bonus = new Kartografowie.Shapes.ShapeOption(null, true);
            try
            {
                var before = manager.Context;
                manager.enabled = false;
                manager.enabled = true;
                Assert.AreSame(before, manager.Context);
                manager.ShapeDrawnEvent.RaiseOnShapeDrawnEvent(bonus);
                Assert.AreEqual(1, coins);
                var panel = Find<CoinCounter>();
                int handlers = channelCoins.OnCoinAdded.GetInvocationList().Length;
                panel.enabled = false;
                panel.enabled = true;
                Assert.AreEqual(handlers, channelCoins.OnCoinAdded.GetInvocationList().Length);
            }
            finally
            {
                channelCoins.OnCoinAdded -= Count;
            }
        }

        [UnityTest]
        public IEnumerator AmbushVisitsFourthSideBeforeInnerRing()
        {
            yield return LoadGame();
            var grid = Find<GridManager>();
            var bounds = grid.GetGridBounds();
            var edge = new Vector2Int(bounds.minX, bounds.minY + 2);
            var inner = edge + Vector2Int.right;
            foreach (var pair in grid.GetSquares(_ => true))
                pair.Value.CellState.SetCellType(pair.Key == inner || pair.Key == edge ? CellType.Default : CellType.Field);
            var card = ScriptableObject.CreateInstance<AmbushCard>();
            card.availableTerrains = new[] { CellType.Monster };
            card.startingCorner = AmbushStartingCorner.TOP_LEFT;
            card.clockwiseCheck = true;
            var single = Find<ShapeSelector>().SingleDefinition;
            card.Options = new[] { new ShapeOption(single) };
            var channel = ScriptableObject.CreateInstance<ShapeDrawnEventSO>();
            int finished = 0;
            channel.OnShapeDrawn += _ => finished++;
            try
            {
                var validator = new ShapeValidator(grid, channel);
                validator.HandleAmbushShape(card);
                Assert.AreEqual(0, finished);
                yield return new WaitForSeconds(.65f);
                Assert.AreEqual(1, finished);
                Assert.AreEqual(CellType.Monster, grid.GetSquareByPosition(edge).CurrentCellType);
                Assert.AreEqual(CellType.Default, grid.GetSquareByPosition(inner).CurrentCellType);
                grid.GetSquareByPosition(inner).CellState.SetCellType(CellType.Field);
                validator.HandleAmbushShape(card);
                Assert.AreEqual(2, finished);
            }
            finally
            {
                Object.Destroy(card);
                Object.Destroy(channel);
            }
        }
    }
}
