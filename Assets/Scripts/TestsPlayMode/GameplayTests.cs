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
        private static T Find<T>() where T : Object => Object.FindAnyObjectByType<T>();

        private static IEnumerator LoadGame()
        {
            yield return SceneManager.LoadSceneAsync("Basic Single Player");
            for (int i = 0; i < 5; i++) yield return null;
            Assert.NotNull(Find<ScoreManager>().Context);
            Assert.AreEqual(121, Find<GridManager>().GetSquares(_ => true).Count);
        }

        [UnityTest]
        public IEnumerator PanelRecoversMissedScore()
        {
            yield return LoadGame();
            var manager = Find<ScoreManager>();
            var panel = Find<ScoreUpdater>();
            var key = panel.edictsHandled[0];
            panel.gameObject.SetActive(false);
            manager.Context.SetScore(panel.season, key, 17);
            manager.OnScoreUpdated.RaiseEvent(panel.season, key, 17);
            panel.gameObject.SetActive(true);
            Assert.AreEqual($"{key.EdictName()}: 17", panel.edictPointsTexts[0].text);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale = 1;
            yield return SceneManager.LoadSceneAsync("Main");
        }

        [UnityTest]
        public IEnumerator SubscriptionsDoNotSurviveSceneChanges()
        {
            for (int i = 0; i < 3; i++)
            {
                yield return LoadGame();
                var channel = Find<ScoreManager>().ShapeDrawnEvent;
                yield return SceneManager.LoadSceneAsync("Main");
                Assert.IsNull(channel.OnShapeDrawn);
            }
            yield return LoadGame();
            var manager = Find<ScoreManager>();
            var channelCoins = manager.OnCoinAddedEvent;
            int coins = 0;
            void Count() => coins++;
            channelCoins.OnCoinAdded += Count;
            var bonus = new GameObject("Bonus").AddComponent<Shape>();
            bonus.IsBonusShape = true;
            try
            {
                var before = manager.Context;
                manager.enabled = false;
                manager.enabled = true;
                Assert.AreSame(before, manager.Context);
                manager.ShapeDrawnEvent.RaiseOnShapeDrawnEvent(bonus);
                Assert.AreEqual(1, coins);
                var panel = Find<ScoreUpdater>();
                int handlers = manager.OnScoreUpdated.OnScoreUpdated.GetInvocationList().Length;
                panel.enabled = false;
                panel.enabled = true;
                Assert.AreEqual(handlers, manager.OnScoreUpdated.OnScoreUpdated.GetInvocationList().Length);
            }
            finally
            {
                channelCoins.OnCoinAdded -= Count;
                Object.Destroy(bonus.gameObject);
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
            var single = new GameObject("Single");
            new GameObject().transform.SetParent(single.transform);
            card.availableShapes = new[] { single };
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
                Object.Destroy(single);
                Object.Destroy(channel);
            }
        }
    }
}
