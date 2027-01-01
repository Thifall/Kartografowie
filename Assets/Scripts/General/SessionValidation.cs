using System;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;

namespace Kartografowie.General
{
    public static class SessionValidation
    {
        private static readonly HashSet<string> Terrain = new(Enum.GetNames(typeof(CellType)));
        private static readonly Dictionary<string, int> Costs = new()
        {
            ["city"] = 1, ["farmland"] = 1, ["forgotten_forest"] = 1, ["great_river"] = 1,
            ["farmstead"] = 2, ["fishing_village"] = 2, ["orchard"] = 2, ["treetop_settlement"] = 2,
            ["village_stream"] = 2, ["wetlands"] = 2, ["rift"] = 0, ["ruins"] = 0
        };
        private static readonly HashSet<string> Ambush = new()
            { "bugbear_assault", "gnoll_raid", "goblin_attack", "kobold_charge" };

        private static bool Board(string[] cells) => cells?.Length == 121 && cells.All(Terrain.Contains);
        private static bool Named<T>(string text, out T value) where T : struct =>
            Enum.TryParse(text, out value) && Enum.IsDefined(typeof(T), value) && value.ToString() == text;

        public static bool Valid(SessionData s)
        {
            if (s == null || s.seed == 0 || s.deckState == 0 || !Board(s.board) ||
                s.map != SessionCatalog.MapA && s.map != SessionCatalog.MapB ||
                !Named(s.phase, out TurnPhase phase) || phase == TurnPhase.Resolving ||
                !Named(s.season, out Seasons season) || s.history == null ||
                s.history.Length != (s.Finished ? 4 : (int)season) ||
                s.edicts?.Length != 4 || s.drawn == null || s.remaining == null ||
                s.ambushPool == null || s.awards == null || s.currentCard == null) return false;

            var rules = ScoreManager.RuleGroups().SelectMany(group => group).ToDictionary(rule => rule.Key);
            if (s.edicts.Any(key => key == null || !rules.ContainsKey(key)) ||
                s.edicts.Select(key => rules[key].RuleType).Distinct().Count() != 4) return false;
            var mountains = new HashSet<int>();
            foreach (var coin in s.awards)
            {
                if (coin == null || coin.card == null) return false;
                if (coin.mountain == -1)
                {
                    if (!Costs.TryGetValue(coin.card, out int cost) || cost != 1) return false;
                }
                else if (coin.mountain < 0 || coin.mountain >= 121 || coin.card.Length != 0 ||
                    s.board[coin.mountain] != nameof(CellType.Mountain) || !mountains.Add(coin.mountain)) return false;
            }
            int previous = 0;
            long total = 0;
            foreach (var entry in s.history)
            {
                if (entry == null || !Board(entry.board) || entry.coinCount < previous || entry.coinCount > s.awards.Length)
                    return false;
                previous = entry.coinCount;
                total += entry.total;
            }
            if (s.Finished) total -= s.edicts.Sum(key => SoloResult.Value(rules[key]));
            if (total != s.score || s.ambushPool.Length != 3 - (int)season ||
                !s.ambushPool.All(Ambush.Contains)) return false;
            var cards = s.drawn.Concat(s.remaining).ToArray();
            if (cards.Any(id => id == null || !Costs.ContainsKey(id) && !Ambush.Contains(id))) return false;
            var enemies = cards.Where(Ambush.Contains).Concat(s.ambushPool).ToArray();
            if (enemies.Distinct().Count() != enemies.Length || s.elapsed < 0 || s.elapsed > s.Limit + 1) return false;
            if (s.Finished) return season == Seasons.Winter && s.elapsed >= s.Limit &&
                s.currentCard == "" && s.drawn.Length == 0 && s.history.Last().board.SequenceEqual(s.board);
            if (Costs.Keys.Any(id => cards.Count(c => c == id) != (id == "ruins" ? 2 : 1)) ||
                s.drawn.Sum(id => Costs.TryGetValue(id, out int cost) ? cost : 0) != s.elapsed ||
                (s.drawn.LastOrDefault() ?? "") != s.currentCard) return false;
            if (s.forcedSquare && (phase != TurnPhase.Placement || s.requiresRuins)) return false;
            if (phase == TurnPhase.Placement) return Costs.ContainsKey(s.currentCard) && s.currentCard != "ruins";
            if (phase == TurnPhase.EndSeason) return s.elapsed >= s.Limit;
            return s.elapsed < s.Limit && s.remaining.Length > 0 &&
                (phase == TurnPhase.AwaitingRuinsCard) == s.requiresRuins;
        }
    }
}
