using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Forests
{
    public class ForestTowerRule : ForestsScoringRule
    {
        private const string RULE_NAME = "scoring.forest_tower";
        private const string RULE_DESCRIPTION = "scoring.forest_tower.description";

        public ForestTowerRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var p in board.Positions)
                if (board[p].Terrain == CellType.Forest && board.Neighbors(p).All(n => board[n].Occupied))
                    yield return At(1, p);
        }
    }
}
