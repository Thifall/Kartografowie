using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    public enum ScoreGeometry
    {
        Cell, Group, Row, Column, Diagonal, Square, CardCoin, MountainCoin
    }

    public sealed class ScoreContribution
    {
        public string RuleKey { get; }
        public int Points { get; }
        public ScoreGeometry Geometry { get; }
        public IReadOnlyList<Vector2Int> Cells { get; }
        public string SourceId { get; }

        public ScoreContribution(string ruleKey, int points, ScoreGeometry geometry,
            IEnumerable<Vector2Int> cells, string sourceId = null)
        {
            RuleKey = ruleKey;
            Points = points;
            Geometry = geometry;
            Cells = cells.ToList().AsReadOnly();
            SourceId = sourceId;
        }
    }

    public sealed class ScoreBreakdown
    {
        public string RuleKey { get; }
        public int Total { get; }
        public IReadOnlyList<ScoreContribution> Contributions { get; }

        public ScoreBreakdown(string ruleKey, IEnumerable<ScoreContribution> contributions)
        {
            RuleKey = ruleKey;
            Contributions = contributions.ToList().AsReadOnly();
            Total = Contributions.Sum(item => item.Points);
        }
    }
}
