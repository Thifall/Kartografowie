using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Forests
{
    public class GroveRule : ForestsScoringRule
    {
        const string RULE_NAME = "scoring.grove";
        const string RULE_DESCRIPTION = @"scoring.grove.description";

        public GroveRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var (geometry, cells) in board.Lines())
                if (cells.Any(p => board[p].Terrain == CellType.Forest))
                    yield return new ScoreContribution(Key, 1, geometry, cells);
        }
    }
}
