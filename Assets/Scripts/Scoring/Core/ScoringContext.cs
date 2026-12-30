using System;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.General;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    public sealed class ScoringContext
    {
        private readonly Dictionary<(Seasons, Edicts), int> scores = new();
        private readonly Dictionary<(Seasons, Edicts), ScoreBreakdown> breakdowns = new();
        public IReadOnlyDictionary<(Seasons, Edicts), ScoreBreakdown> Breakdowns { get; }
        private readonly Dictionary<Edicts, ScoringRule> cards = new();
        public IReadOnlyDictionary<(Seasons, Edicts), int> Scores => scores;
        public IReadOnlyDictionary<Edicts, ScoringRule> Cards => cards;
        public int SeasonTotal(Seasons season) => scores.Where(p => p.Key.Item1 == season).Sum(p => p.Value);
        public int TotalScore => scores.Values.Sum();

        public ScoringContext(IReadOnlyList<ScoringRule> ordered)
        {
            Breakdowns = new System.Collections.ObjectModel.ReadOnlyDictionary<(Seasons, Edicts), ScoreBreakdown>(breakdowns);
            if (ordered.Count != 4 || ordered.Select(rule => rule.RuleType).Distinct().Count() != 4)
                throw new ArgumentException("Expected four different scoring categories.", nameof(ordered));
            for (int i = 0; i < 4; i++) cards.Add((Edicts)i, ordered[i]);
        }

        public IEnumerable<Edicts> ActiveEdicts(Seasons season)
        {
            yield return (Edicts)(int)season;
            yield return (Edicts)(((int)season + 1) % 4);
        }

        public void SetScore(Seasons season, Edicts edict, int points)
        {
            breakdowns.Remove((season, edict));
            scores[(season, edict)] = points;
        }

        internal void Record(Seasons season, Edicts edict, ScoreBreakdown score)
        {
            breakdowns.Add((season, edict), score);
            scores[(season, edict)] = score.Total;
        }

        public int GetScore(Seasons season, Edicts edict) => scores.GetValueOrDefault((season, edict));
    }
}
