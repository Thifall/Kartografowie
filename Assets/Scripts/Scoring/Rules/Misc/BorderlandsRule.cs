using Kartografowie.Assets.Scripts.Grid.Runtime;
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

        public override int CalculateScore(GridManager gridManager)
        {
            var (left, right, bottom, top) = gridManager.GetGridBounds();
            int lines = 0;
            for (int x = left; x <= right; x++)
                if (gridManager.GetSquaresInColumn(x).All(c => c.CellState.IsFilled)) lines++;
            for (int y = bottom; y <= top; y++)
                if (gridManager.GetSquaresInRow(y).All(c => c.CellState.IsFilled)) lines++;
            return lines * 6;
        }
    }
}
