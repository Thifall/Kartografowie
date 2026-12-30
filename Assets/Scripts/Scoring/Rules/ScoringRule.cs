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

        protected abstract IEnumerable<ScoreContribution> Collect(ScoringBoard board);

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
