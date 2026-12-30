using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Misc
{
    public class LostLandsRule : MiscScoringRule
    {
        private const string RULE_NAME = "scoring.lost_lands";
        private const string RULE_DESCRIPTION = "scoring.lost_lands.description";
        public LostLandsRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            // Largest occupied square ending at each top-right corner, with zero padding.
            var sizes = new int[board.Width + 1, board.Height + 1];
            int best = 0;
            var corner = board.Min;
            foreach (var p in board.Positions)
            {
                if (!board[p].Occupied) continue;
                int x = p.x - board.Min.x + 1;
                int y = p.y - board.Min.y + 1;
                int side = 1 + Mathf.Min(sizes[x - 1, y], Mathf.Min(sizes[x, y - 1], sizes[x - 1, y - 1]));
                sizes[x, y] = side;
                if (side <= best) continue;
                best = side;
                corner = p;
            }
            if (best == 0) yield break;

            var square = new List<Vector2Int>(best * best);
            for (int y = corner.y - best + 1; y <= corner.y; y++)
            for (int x = corner.x - best + 1; x <= corner.x; x++)
                square.Add(new Vector2Int(x, y));
            yield return new ScoreContribution(Key, best * 3, ScoreGeometry.Square, square);
        }
    }
}
