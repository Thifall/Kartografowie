using Kartografowie.Assets.Scripts.Scoring.Events;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.General;
using TMPro;
using UnityEngine;

namespace Kartografowie
{
    public class EdictUI : MonoBehaviour
    {
        public OnScoringRuleAddedEventSO onScoringRuleAdded;
        public TextMeshProUGUI RuleName;
        public TextMeshProUGUI RuleDescription;
        public Edicts EdictType;

        void OnEnable()
        {
            onScoringRuleAdded.OnScoringRuleAdded += HandleScoringRuleAdded;
            var manager = FindAnyObjectByType<Assets.Scripts.Scoring.Core.ScoreManager>();
            if (manager != null && manager.Context != null && manager.Context.Cards.TryGetValue(EdictType, out var card))
                HandleScoringRuleAdded(card, EdictType);
        }

        private void OnDisable()
        {
            if (onScoringRuleAdded != null)
                onScoringRuleAdded.OnScoringRuleAdded -= HandleScoringRuleAdded;
        }

        private void HandleScoringRuleAdded(ScoringRule rule, Edicts edicts)
        {
           if (edicts == EdictType)
            {
                RuleName.text = rule.GetName();
                RuleDescription.text = rule.GetDescription();
            }
        }
    }
}
