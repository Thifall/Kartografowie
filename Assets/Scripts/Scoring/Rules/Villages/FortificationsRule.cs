using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public class FortificationsRule : VillageScoringRule
    {
        private const string RULE_NAME = "scoring.fortifications";
        private const string RULE_DESCRIPTION = "scoring.fortifications.description";
        public FortificationsRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            var second = board.Groups(CellType.Village)
                .OrderByDescending(group => group.Count).Skip(1).FirstOrDefault();
            if (second != null)
                yield return new ScoreContribution(Key, second.Count * 2, ScoreGeometry.Group, second);
        }
    }
}
