using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using Kartografowie.Assets.Scripts.Scoring.Core;
using System.Collections.Generic;
using UnityEngine;


namespace Kartografowie.Assets.Scripts.Scoring.Rules
{
    public abstract class ScoringRule
    {
        public string Key { get; }
        private readonly string RuleDescription;

        public ScoringRule(string ruleName, string ruleDescription)
        {
            Key = ruleName;
            RuleDescription = ruleDescription;
        }

        public abstract RuleType RuleType { get; }

        public virtual int CalculateScore(GridManager gridManager) =>
            Evaluate(ScoringBoard.Capture(gridManager)).Total;

        public ScoreBreakdown Evaluate(ScoringBoard board) => new(Key, Collect(board));

        protected virtual IEnumerable<ScoreContribution> Collect(ScoringBoard board) =>
            throw new System.NotSupportedException(Key);

        protected ScoreContribution At(int points, Vector2Int p) =>
            new(Key, points, ScoreGeometry.Cell, new[] { p });

        public string GetDescription()
        {
            return GameText.Get(RuleDescription);
        }
        public string GetName()
        {
            return GameText.Get(Key);
        }

        protected List<List<GridCell>> GetClusters(GridManager gridManager, CellType cellType)
        {
            var typedSquares = gridManager.GetSquares(c => c.CurrentCellType == cellType);
            var visited = new HashSet<Vector2Int>();
            var clusters = new List<List<GridCell>>();
            foreach (var kv in typedSquares)
            {
                var startPosition = kv.Key;

                if (visited.Contains(startPosition)) continue;
                var squaresToVisit = new Queue<Vector2Int>();

                var cluster = new List<GridCell>();
                squaresToVisit.Enqueue(startPosition);
                while (squaresToVisit.Count > 0)
                {
                    var currentSquare = squaresToVisit.Dequeue();
                    if (visited.Contains(currentSquare)) continue;
                    cluster.Add(typedSquares[currentSquare]);
                    visited.Add(currentSquare);

                    foreach (var direction in new Vector2Int[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                    {
                        var neighbor = currentSquare + direction;
                        if (typedSquares.ContainsKey(neighbor) && !visited.Contains(neighbor))
                        {
                            squaresToVisit.Enqueue(neighbor);
                        }
                    }
                }
                clusters.Add(cluster);
                Debug.Log($"Znaleziono klaster {cellType} o rozmiarze {cluster.Count} w pozycji {startPosition}");
            }
            return clusters;
        }
    }

    public enum RuleType
    {
        Misc,
        Forests,
        Villages = 2,
        PlainsAndWaters,
        Monsters = 4,
        Coins = 5
    }
}
