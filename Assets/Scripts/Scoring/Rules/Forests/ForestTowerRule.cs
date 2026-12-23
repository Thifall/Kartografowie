using Kartografowie.Assets.Scripts.Grid.Runtime;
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

        public override int CalculateScore(GridManager gridManager)
        {
            var points = 0;

            var forestCells = gridManager.GetSquares(c => c.CurrentCellType == General.CellType.Forest);
            foreach (var cell in forestCells)
            {
                var gridPos = cell.Key;
                if (gridManager.IsSquareRestricted(gridPos + Vector2Int.up) &&
                    gridManager.IsSquareRestricted(gridPos + Vector2Int.down) &&
                    gridManager.IsSquareRestricted(gridPos + Vector2Int.left) &&
                    gridManager.IsSquareRestricted(gridPos + Vector2Int.right))
                {
                    points++;
                }
            }

            Debug.Log($"Points for rule \"{RULE_NAME}\": {points}");
            return points;
        }
    }
}
