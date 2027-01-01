using System;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.Cards;

namespace Kartografowie.General
{
    public sealed class SessionCatalog
    {
        public const string MapA = "map-a", MapB = "map-b";
        public readonly IReadOnlyDictionary<string, DiscoveryCard> Cards;
        public readonly IReadOnlyDictionary<string, ScoringRule> Rules;

        public SessionCatalog(IEnumerable<DiscoveryCard> cards)
        {
            Cards = cards.Distinct().ToDictionary(card => card.CardId);
            Rules = ScoreManager.RuleGroups().SelectMany(group => group).ToDictionary(rule => rule.Key);
            if (Cards.Keys.Any(string.IsNullOrWhiteSpace) || Rules.Keys.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("Missing session identifier.");
        }
    }
}
