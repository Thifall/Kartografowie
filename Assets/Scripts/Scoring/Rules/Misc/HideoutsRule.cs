using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Misc
{
    public class HideoutsRule : MiscScoringRule
    {
        private const string RULE_NAME = "scoring.hideouts";
        private const string RULE_DESCRIPTION = @"scoring.hideouts.description";


        public HideoutsRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var p in board.Positions)
                if (!board[p].Occupied && board.Neighbors(p).All(n => board[n].Occupied))
                    yield return At(1, p);
        }
    }
}
