using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters
{
    public class GoldenGranaryRule : PlainsAndWatersScoringRule
    {
        private const string RULE_NAME = "scoring.golden_granary";
        private const string RULE_DESCRIPTION = @"scoring.golden_granary.description";

        public GoldenGranaryRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var p in board.Positions)
            {
                var cell = board[p];
                if (cell.Terrain == CellType.Field && cell.HasRuins)
                    yield return At(3, p);
                if (cell.Terrain == CellType.Water && board.Neighbors(p).Any(n => board[n].HasRuins))
                    yield return At(1, p);
            }
        }
    }
}
