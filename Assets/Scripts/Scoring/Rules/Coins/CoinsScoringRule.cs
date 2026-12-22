using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Coins
{
    public class CoinsScoringRule : ScoringRule
    {
        private const string _ruleName = "scoring.coins";
        private const string _ruleDescription = "scoring.coins.description";
        private readonly CoinTracker _coinTracker;

        public CoinsScoringRule(CoinTracker coinTracker) : base(_ruleName, _ruleDescription)
        {
            _coinTracker = coinTracker;
        }


        public override RuleType RuleType => RuleType.Coins;

        public override int CalculateScore(GridManager gridManager)
        {
            return _coinTracker.CoinsCount;
        }
    }
}
