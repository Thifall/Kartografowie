using System.Collections;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        [UnityTest]
        public IEnumerator BothMapsProjectEveryCellIntoThePreviewAfterResize()
        {
            foreach (var variant in new[] { false, true })
            {
                yield return Scenario(variant, true);
                var view = Find<GameplayCoordinator>().Viewport;
                var grid = Find<GridManager>();
                var camera = Camera.main;
                var original = camera.rect;
                try
                {
                    Assert.AreEqual(view.Bounds.width, view.Bounds.height, 1f);
                    CheckCells(view, grid, camera);
                    foreach (var rect in new[] { new Rect(0,0,.65f,1), new Rect(0,0,1,.6f) })
                    {
                        camera.rect = rect;
                        var pixels = camera.pixelRect;
                        float side = Mathf.Min(pixels.width, pixels.height) * .75f;
                        view.Fit(new Rect(pixels.center - Vector2.one * side * .5f, Vector2.one * side));
                        CheckCells(view, grid, camera);
                    }
                }
                finally
                {
                    camera.rect = original;
                    view.Refresh();
                }
            }
        }

        private static void CheckCells(MapViewport view, GridManager grid, Camera camera)
        {
            for (int x = 0; x < 11; x++)
            for (int y = 0; y < 11; y++)
            {
                var cell = grid.GetSquareByPosition(new Vector2Int(x, y));
                Vector2 pixel = camera.WorldToScreenPoint(cell.transform.position);
                var expected = Rect.NormalizedToPoint(view.Bounds, new Vector2((x+.5f)/11, (y+.5f)/11));
                Assert.Less(Vector2.Distance(pixel, expected), 1.5f, $"Cell {x},{y}");
                Assert.IsTrue(view.TryCell(pixel, out var snapped));
                Assert.AreEqual(new Vector2Int(x,y), grid.WorldToGrid(snapped));
            }
        }

        [UnityTest]
        public IEnumerator PointerRejectsPanelsAndOverlaysAndAllowsCancellation()
        {
            yield return Scenario(false, true);
            var desk = Find<GameplayCoordinator>();
            var preview = Find<ShapePreview>();
            var deck = Find<DeckManager>();
            var grid = Find<GridManager>();
            deck.DrawCard();
            yield return null;
            var point = (Vector2)Camera.main.WorldToScreenPoint(grid.GetGridOriginTraverse());
            var board = Snapshot(grid);
            Assert.IsFalse(desk.BoardInput.TrySelect(Vector2.zero));
            var overlay = new GameObject("BlockingPanel", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)overlay.transform;
            rect.SetParent(desk.GetComponentInParent<Canvas>().rootCanvas.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Canvas.ForceUpdateCanvases();
            Assert.IsFalse(desk.BoardInput.TrySelect(point));
            yield return null;
            Assert.IsFalse(desk.BoardInput.TrySelect(point));
            Assert.IsNull(preview.SelectedPosition);
            overlay.SetActive(false);
            Object.Destroy(overlay);
            Assert.IsTrue(desk.BoardInput.TrySelect(point));
            Assert.IsTrue(preview.CanConfirm);
            preview.RotateShape();
            preview.FlipShape();
            preview.CancelSelection();
            Assert.IsFalse(preview.CanConfirm);
            preview.ConfirmPending();
            Assert.AreEqual(board, Snapshot(grid));
        }
    }
}
