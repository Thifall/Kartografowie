using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public static class ScoreDetails
    {
        public static string Describe(ScoreBreakdown score, ScoringBoard board)
        {
            if (score.Contributions.Count == 0)
                return GameText.Get(score.RuleKey switch
                {
                    "scoring.coins" => "score.no_coins",
                    "scoring.monsters" => "score.no_penalty",
                    _ => "score.no_hits"
                });

            var terms = score.Contributions.GroupBy(c => (c.Geometry, c.Points, Label(c, board)));
            return string.Join("\n", terms.Select(group =>
            {
                var (geometry, points, label) = group.Key;
                int count = group.Count();
                if (geometry == ScoreGeometry.Square)
                {
                    int side = group.First().Cells.Select(p => p.x).Distinct().Count();
                    return $"{label} {side}×{side}   {side} × {points / side}";
                }
                if (geometry == ScoreGeometry.Group && score.RuleKey is "scoring.great_city" or "scoring.fortifications")
                {
                    count = group.First().Cells.Count;
                    points /= count;
                }
                string factor = points < 0 ? $"({points})" : points.ToString();
                return $"{label}   {count} × {GameText.Format("game.points", factor)}";
            }));
        }

        private static string Label(ScoreContribution item, ScoringBoard board)
        {
            string key = item.Geometry switch
            {
                ScoreGeometry.Row => "score.rows",
                ScoreGeometry.Column => "score.columns",
                ScoreGeometry.Diagonal => "score.diagonals",
                ScoreGeometry.Square => "score.square",
                ScoreGeometry.CardCoin => "score.card_coins",
                ScoreGeometry.MountainCoin => "score.mountain_coins",
                ScoreGeometry.Group when item.RuleKey != "scoring.fortifications" &&
                    item.RuleKey != "scoring.great_city" => "score.groups",
                _ when item.Points < 0 => "score.penalty_cells",
                _ => board[item.Cells[0]].Terrain switch
                {
                    CellType.Field => "score.cells",
                    CellType.Water => "terrain.water",
                    CellType.Mountain => "terrain.mountain",
                    CellType.Forest => "terrain.forest",
                    CellType.Village => "terrain.village",
                    _ => "score.cells"
                }
            };
            return GameText.Get(key);
        }
    }
}
