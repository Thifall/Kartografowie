using Kartografowie.Assets.Scripts.Grid.Runtime;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Forests
{
    public class GroveRule : ForestsScoringRule
    {
        const string RULE_NAME = "scoring.grove";
        const string RULE_DESCRIPTION = @"scoring.grove.description";

        public GroveRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        public override int CalculateScore(GridManager gridManager)
        {
            var (minX, maxX, minY, maxY) = gridManager.GetGridBounds();
            var points = 0;
            for (int i = minX; i <= maxX; i++)
            {
                if (gridManager.GetSquaresInColumn(i).Any(c => c.CurrentCellType == General.CellType.Forest))
                {
                    points++;
                }
            }
            for (int i = minY; i <= maxY; i++)
            {
                if (gridManager.GetSquaresInRow(i).Any(c => c.CurrentCellType == General.CellType.Forest))
                {
                    points++;
                }
            }
            Debug.Log($"Points for rule \"{RULE_NAME}\": {points}");
            return points;
        }
    }
}
