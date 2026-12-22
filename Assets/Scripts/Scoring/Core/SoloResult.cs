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
            LesnaWarta => 25,
            LesnaWieza => 17,
            Zagajnik => 22,
            GorskieOstepy => 18,
            PolnyStaw => 24,
            ZlotySpichlerz => 20,
            DolinaMagow => 22,
            RozlegleNabrzeze => 27,
            Kolonia => 16,
            ZyzneRowniny => 21,
            WielkieMiasto => 16,
            Umocnienia => 20,
            Pogranicze => 24,
            TraktHandlowy => 24,
            UtraconeWlosci => 24,
            Kryjowki => 20,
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
