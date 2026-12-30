using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Misc
{
    public class TradeRouteRule : MiscScoringRule
    {
        private const string RULE_NAME = "scoring.trade_route";
        private const string RULE_DESCRIPTION = "scoring.trade_route.description";

        public TradeRouteRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            for (int y = board.Max.y; y >= board.Min.y; y--)
            {
                var diagonal = new List<Vector2Int>();
                var p = new Vector2Int(board.Min.x, y);
                while (p.x <= board.Max.x && p.y >= board.Min.y && board[p].Occupied)
                {
                    diagonal.Add(p);
                    p += Vector2Int.right + Vector2Int.down;
                }
                if (p.y < board.Min.y || p.x > board.Max.x)
                    yield return new ScoreContribution(Key, 3, ScoreGeometry.Diagonal, diagonal);
            }
        }
    }
}
