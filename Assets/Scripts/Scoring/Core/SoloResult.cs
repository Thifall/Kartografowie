using System;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.Assets.Scripts.Scoring.Rules.Forests;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.Rules.Villages;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    public sealed class SoloResult
    {
        public int Total { get; }
        public int Deduction { get; }
        public int Rating => Total - Deduction;
        public string Title => TitleFor(Rating);

        public SoloResult(int total, IReadOnlyList<int> values)
        {
            if (values == null || values.Count != 4 || values.Any(value => value < 0))
                throw new ArgumentException("Expected four solo values.", nameof(values));
            Total = total;
            Deduction = values.Sum();
        }

        public static SoloResult From(ScoringContext context) =>
            new(context.TotalScore, context.Cards.Values.Select(Value).ToArray());

        // Bottom-right stars on the Polish base game cards, not the per-cell awards.
        public static int Value(ScoringRule card) => card switch
        {
            ForestWatchRule => 25,
            ForestTowerRule => 17,
            GroveRule => 22,
            MountainWildsRule => 18,
            FieldPondRule => 24,
            GoldenGranaryRule => 20,
            MageValleyRule => 22,
            WideShoreRule => 27,
            ColonyRule => 16,
            FertilePlainsRule => 21,
            GreatCityRule => 16,
            FortificationsRule => 20,
            BorderlandsRule => 24,
            TradeRouteRule => 24,
            LostLandsRule => 24,
            HideoutsRule => 20,
            _ => throw new ArgumentException($"Missing solo value for {card?.GetType().Name}", nameof(card))
        };

        public static string TitleFor(int rating) => rating switch
        {
            >= 30 => GameText.Get("solo.rank_0"),
            >= 20 => GameText.Get("solo.rank_1"),
            >= 10 => GameText.Get("solo.rank_2"),
            >= 0 => GameText.Get("solo.rank_3"),
            >= -5 => GameText.Get("solo.rank_4"),
            >= -10 => GameText.Get("solo.rank_5"),
            >= -20 => GameText.Get("solo.rank_6"),
            >= -30 => GameText.Get("solo.rank_7"),
            _ => GameText.Get("solo.rank_8")
        };
    }
}
