using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using System.Collections.Generic;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Coins
{
    public class CoinsScoringRule : ScoringRule
    {
        internal const string RuleKey = "scoring.coins";
        private const string _ruleDescription = "scoring.coins.description";
        private readonly CoinTracker _coinTracker;

        public CoinsScoringRule(CoinTracker coinTracker) : base(RuleKey, _ruleDescription)
        {
            _coinTracker = coinTracker;
        }


        public override RuleType RuleType => RuleType.Coins;

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board) => _coinTracker.Awards;

        public override int CalculateScore(GridManager gridManager) => _coinTracker.CoinsCount;
    }
}
