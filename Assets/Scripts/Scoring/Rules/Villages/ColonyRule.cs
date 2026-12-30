using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public class ColonyRule : VillageScoringRule
    {
        private const string RULE_NAME = "scoring.colony";
        private const string RULE_DESCRIPTION = @"scoring.colony.description";

        public ColonyRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var group in board.Groups(CellType.Village))
                if (group.Count >= 6)
                    yield return new ScoreContribution(Key, 8, ScoreGeometry.Group, group);
        }
    }
}
