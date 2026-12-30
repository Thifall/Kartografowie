using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters
{
    public class MageValleyRule : PlainsAndWatersScoringRule
    {
        private const string RULE_NAME = "scoring.mage_valley";
        private const string RULE_DESCRIPTION = @"scoring.mage_valley.description";
        public MageValleyRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var p in board.Positions)
            {
                var terrain = board[p].Terrain;
                if (terrain != CellType.Water && terrain != CellType.Field) continue;
                if (board.Neighbors(p).Any(n => board[n].Terrain == CellType.Mountain))
                    yield return At(terrain == CellType.Water ? 2 : 1, p);
            }
        }
    }
}
