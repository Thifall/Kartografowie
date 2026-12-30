using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Forests
{
    public class ForestWatchRule : ForestsScoringRule
    {
        private const string RULE_NAME = "scoring.forest_watch";
        private const string DESCRIPTION = @"scoring.forest_watch.description";

        public ForestWatchRule() : base(RULE_NAME, DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var p in board.Positions)
                if (board.IsEdge(p) && board[p].Terrain == CellType.Forest)
                    yield return At(1, p);
        }
    }
}
