using Kartografowie.General;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public abstract class VillageScoringRule : ScoringRule
    {
        protected VillageScoringRule(string ruleName, string ruleDescription) : base(ruleName, ruleDescription)
        {
        }
        public override RuleType RuleType => RuleType.Villages;
    }
}
