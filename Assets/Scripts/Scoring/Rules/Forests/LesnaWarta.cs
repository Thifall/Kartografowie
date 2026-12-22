using Kartografowie.Assets.Scripts.Grid.Runtime;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Forests
{
    public class LesnaWarta : ForestsScoringRule
    {
        private const string RULE_NAME = "scoring.forest_watch";
        private const string DESCRIPTION = @"scoring.forest_watch.description";

        public LesnaWarta() : base(RULE_NAME, DESCRIPTION)
        {
        }

        public override int CalculateScore(GridManager gridManager)
        {
            var bounds = gridManager.GetGridBounds();
            int points = 0;

            points += gridManager.GetSquares((c) => c.CurrentCellType == General.CellType.Forest &&
            (
             c.GridPosition.x == bounds.minX || c.GridPosition.x == bounds.maxX
             || c.GridPosition.y == bounds.minY || c.GridPosition.y == bounds.maxY
            )).Count;

            Debug.Log($"Punkty za regułę \"{RULE_NAME}\": {points}");
            return points;
        }
    }
}
