using System;
using System.Diagnostics;
using System.Linq;
using Kartografowie.Assets.Scripts.Shapes;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

namespace Kartografowie.TestsEditorMode
{
    public class PlacementBenchmarks : BoardTests
    {
        [TestCase("empty", true)]
        [TestCase("isolated", false)]
        [TestCase("full", false)]
        public void ValidateBoard(string board, bool expected)
        {
            var layout = string.Join("/", Enumerable.Range(0, 11).Select(y =>
                new string(Enumerable.Range(0, 11).Select(x =>
                    board == "empty" || (board == "isolated" && (x+y)%2 == 0) ? '.' : 'X').ToArray())));
            var grid = CreateGrid(layout);
            var validator = new ShapeValidator(grid, null);
            var shapes = new[] { new Kartografowie.Shapes.ShapeOption(AssetDatabase.LoadAssetAtPath<Kartografowie.Shapes.ShapeDefinition>("Assets/Data/Shapes/L.asset")) };
            for (int i = 0; i < 5; i++) Assert.AreEqual(expected, validator.CanFitShape(shapes));
            var ticks = new long[51];
            var bytes = new long[ticks.Length];
            int logs = 0;
            void Count(string message, string stack, LogType type) => logs++;
            Application.logMessageReceived += Count;
            try
            {
                for (int i = 0; i < ticks.Length; i++)
                {
                    Profiler.BeginSample("KART20.CanFitShape");
                    bool actual;
                    try
                    {
                        long initial = Profiler.GetMonoUsedSizeLong();
                        long start = Stopwatch.GetTimestamp();
                        actual = validator.CanFitShape(shapes);
                        ticks[i] = Stopwatch.GetTimestamp() - start;
                        bytes[i] = Profiler.GetMonoUsedSizeLong() - initial;
                    }
                    finally { Profiler.EndSample(); }
                    Assert.AreEqual(expected, actual);
                }
            }
            finally { Application.logMessageReceived -= Count; }
            Array.Sort(ticks);
            Array.Sort(bytes);
            UnityEngine.Debug.Log($"KART20 {board} ns={ticks[25]*1000000000L/Stopwatch.Frequency} bytes={bytes[25]} logs={logs}");
            Assert.Zero(logs);
        }
    }
}
