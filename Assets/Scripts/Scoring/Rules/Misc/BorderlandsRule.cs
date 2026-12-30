using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Misc
{
    public class BorderlandsRule : MiscScoringRule
    {
        private const string RULE_NAME = "scoring.borderlands";
        private const string RULE_DESCRIPTION = "scoring.borderlands.description";

        public BorderlandsRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var (geometry, cells) in board.Lines())
                if (cells.All(p => board[p].Occupied))
                    yield return new ScoreContribution(Key, 6, geometry, cells);
        }
    }
}
