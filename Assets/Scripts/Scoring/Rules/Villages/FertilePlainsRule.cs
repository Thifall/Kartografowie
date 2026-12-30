using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public class FertilePlainsRule : VillageScoringRule
    {
        private const string RULE_NAME = "scoring.fertile_plains";
        private const string RULE_DESCRIPTION = @"scoring.fertile_plains.description";

        public FertilePlainsRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var group in board.Groups(CellType.Village))
            {
                var neighbors = group.SelectMany(board.Neighbors).Select(p => board[p].Terrain)
                    .Where(t => t != CellType.Default && t != CellType.Chasm && t != CellType.Village);
                if (neighbors.Distinct().Count() >= 3)
                    yield return new ScoreContribution(Key, 3, ScoreGeometry.Group, group);
            }
        }
    }
}
