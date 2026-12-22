using Kartografowie.Assets.Scripts.Grid.Runtime;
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
        public override int CalculateScore(GridManager gridManager)
        {
            var mountains = gridManager.GetSquares(c => c.CurrentCellType == CellType.Mountain);
            var connected = new HashSet<Vector2Int>();
            foreach (var forest in GetClusters(gridManager, CellType.Forest))
            {
                var adjacent = forest.SelectMany(cell => Generals.Directions.Select(d => cell.GridPosition + d))
                    .Where(mountains.ContainsKey).Distinct().ToList();
                if (adjacent.Count >= 2) connected.UnionWith(adjacent);
            }
            return 3 * connected.Count;
        }
    }
}
