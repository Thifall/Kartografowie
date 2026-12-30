using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    public sealed class SeasonSnapshot
    {
        public Seasons Season { get; }
        public string Variant { get; }
        public ScoringBoard Board { get; }
        public IReadOnlyDictionary<Edicts, ScoreBreakdown> Scores { get; }
        public int Total { get; }

        internal SeasonSnapshot(Seasons season, string variant, ScoringBoard board,
            IReadOnlyDictionary<Edicts, ScoreBreakdown> scores)
        {
            Season = season;
            Variant = variant;
            Board = board;
            Scores = scores;
            Total = scores.Values.Sum(score => score.Total);
        }
    }
}
