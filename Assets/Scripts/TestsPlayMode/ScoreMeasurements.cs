#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        private static double P95(List<float> samples)
        {
            samples.Sort();
            return samples[Mathf.CeilToInt(.95f * samples.Count) - 1] * 1000;
        }

        [UnityTest, Timeout(240000)]
        public IEnumerator MeasureDenseScoreViewsA1() => MeasureDenseScoreViews(false, 1);
        [UnityTest, Timeout(240000)]
        public IEnumerator MeasureDenseScoreViewsA2() => MeasureDenseScoreViews(false, 2);
        [UnityTest, Timeout(240000)]
        public IEnumerator MeasureDenseScoreViewsA3() => MeasureDenseScoreViews(false, 3);
        [UnityTest, Timeout(240000)]
        public IEnumerator MeasureDenseScoreViewsB1() => MeasureDenseScoreViews(true, 1);
        [UnityTest, Timeout(240000)]
        public IEnumerator MeasureDenseScoreViewsB2() => MeasureDenseScoreViews(true, 2);
        [UnityTest, Timeout(240000)]
        public IEnumerator MeasureDenseScoreViewsB3() => MeasureDenseScoreViews(true, 3);

        private static IEnumerator MeasureDenseScoreViews(bool variantB, int pass)
        {
            var clock = new Stopwatch();
            for (int run = 0; run < 3; run++)
            {
                int mode = (pass - 1 + run) % 3;
                yield return Scenario(variantB, true, mode == 2);
                var manager = Find<ScoreManager>();
                var grid = Find<GridManager>();
                var deck = Find<DeckManager>();
                var preview = Find<ShapePreview>();
                var cards = Object.FindObjectsByType<EdictCard>().Where(c => c.Active).OrderBy(c => c.Slot).ToArray();
                var click = new PointerEventData(EventSystem.current);
                foreach (var cell in grid.GetAvailableEmptySquares().ToList())
                {
                    var p = cell.GridPosition;
                    if (p.y > 1) cell.SetCellType((p.x + p.y) % 2 == 0 ? CellType.Field : CellType.Water);
                }
                manager.ShapeDrawnEvent.RaiseOnShapeDrawnEvent(null);
                for (int i = 0; i < 30; i++) yield return null;
                clock.Restart();
                manager.EvaluateSeason(Seasons.Spring);
                double logic = clock.Elapsed.TotalMilliseconds;
                clock.Restart();
                if (mode > 0) cards[0].OnPointerClick(click);
                double first = clock.Elapsed.TotalMilliseconds;
                double geometry = 0, canvas = 0;
                for (int i = 0; i < 100; i++)
                {
                    clock.Restart();
                    if (mode > 0) cards[1 - i % 2].OnPointerClick(click);
                    geometry += clock.Elapsed.TotalMilliseconds;
                    clock.Restart();
                    Canvas.ForceUpdateCanvases();
                    canvas += clock.Elapsed.TotalMilliseconds;
                    yield return null;
                }
                var frames = new List<float>(32768);
                double until = Time.realtimeSinceStartupAsDouble + 30;
                while (Time.realtimeSinceStartupAsDouble < until)
                {
                    yield return null;
                    frames.Add(Time.unscaledDeltaTime);
                }
                long bytes = System.GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 1000; i++) manager.Preview(Seasons.Spring);
                bytes = System.GC.GetAllocatedBytesForCurrentThread() - bytes;
                if (mode > 0) cards[0].OnPointerClick(click);
                deck.DrawCard();
                var moves = new List<float>(200);
                for (int i = 0; i < 200; i++)
                {
                    preview.SelectPosition(grid.GetGridOriginTraverse() + Vector3.right * (i % 10) * grid.GetSquareSize());
                    yield return null;
                    moves.Add(Time.unscaledDeltaTime);
                }
                Debug.Log($"R01PROFILE map={(variantB ? "B" : "A")} pass={pass} mode={mode} logic_ms={logic:F4} first_ms={first:F4} " +
                    $"switch100_ms={geometry:F3} canvas100_ms={canvas:F3} cache1000_bytes={bytes} " +
                    $"idle_p95_ms={P95(frames):F3} move_p95_ms={P95(moves):F3} frames={frames.Count}");
            }
        }
    }
}
#endif
