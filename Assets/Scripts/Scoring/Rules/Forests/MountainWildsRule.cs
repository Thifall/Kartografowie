using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Forests
{
    public class MountainWildsRule : ForestsScoringRule
    {
        private const string _ruleName = "scoring.mountain_wilds";
        private const string _ruleDescription = "scoring.mountain_wilds.description";

        public MountainWildsRule() : base(_ruleName, _ruleDescription)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            var awarded = new HashSet<Vector2Int>();
            foreach (var forest in board.Groups(CellType.Forest))
            {
                var mountains = forest.SelectMany(board.Neighbors)
                    .Where(p => board[p].Terrain == CellType.Mountain).Distinct().ToList();
                if (mountains.Count < 2) continue;
                foreach (var p in mountains)
                    if (awarded.Add(p)) yield return At(3, p);
            }
        }
    }
}
