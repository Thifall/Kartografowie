using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Misc
{
    public class UtraconeWlosci : MiscScoringRule
    {
        private const string RULE_NAME = "Utracone Włości";
        private const string RULE_DESCRIPTION = "Zdobądź 3 punkty za każdy obszar wzdłuż jednej krawędzi największego kwadratu złożonego z wypełnionych obszarów";
        public UtraconeWlosci() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        public override int CalculateScore(GridManager gridManager)
        {
            var (left, right, bottom, top) = gridManager.GetGridBounds();
            // The largest filled square ending here extends the smallest of three neighbours.
            var side = new int[right - left + 2, top - bottom + 2];
            int best = 0;
            for (int x = left; x <= right; x++)
            for (int y = bottom; y <= top; y++)
            {
                if (!gridManager.TryGetCell(new Vector2Int(x, y), out var cell) || cell.CellState.IsEmpty) continue;
                int i = x - left + 1, j = y - bottom + 1;
                side[i, j] = 1 + Mathf.Min(side[i-1, j-1], Mathf.Min(side[i-1, j], side[i, j-1]));
                best = Mathf.Max(best, side[i, j]);
            }
            return 3 * best;
        }
    }
}
