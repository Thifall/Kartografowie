using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public class GreatCityRule : VillageScoringRule
    {
        private const string RULE_NAME = "scoring.great_city";
        private const string RULE_DESCRIPTION = "scoring.great_city.description";
        public GreatCityRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            var city = board.Groups(CellType.Village)
                .Where(group => !group.SelectMany(board.Neighbors).Any(n => board[n].Terrain == CellType.Mountain))
                .OrderByDescending(group => group.Count).FirstOrDefault();
            if (city != null)
                yield return new ScoreContribution(Key, city.Count, ScoreGeometry.Group, city);
        }
    }
}
