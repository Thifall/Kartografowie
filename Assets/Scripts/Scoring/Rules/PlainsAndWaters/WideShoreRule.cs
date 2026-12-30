using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters
{
    public class WideShoreRule : PlainsAndWatersScoringRule
    {
        private const string RULE_NAME = "scoring.wide_shore";
        private const string RULE_DESCRIPTION = @"scoring.wide_shore.description";

        public WideShoreRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var terrain in new[] { CellType.Field, CellType.Water })
            {
                var other = terrain == CellType.Field ? CellType.Water : CellType.Field;
                foreach (var group in board.Groups(terrain))
                {
                    if (group.Any(board.IsEdge)) continue;
                    if (group.SelectMany(board.Neighbors).Any(n => board[n].Terrain == other)) continue;
                    yield return new ScoreContribution(Key, 3, ScoreGeometry.Group, group);
                }
            }
        }
    }
}
