using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Monsters
{
    public class MonsterPenaltyRule : ScoringRule
    {
        private const string _ruleName = "scoring.monsters";
        private const string _ruleDescription = "scoring.monsters.description";

        public MonsterPenaltyRule() : base(_ruleName, _ruleDescription)
        {
        }


        public override RuleType RuleType => RuleType.Monsters;

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var p in board.Positions)
                if (!board[p].Occupied && board.Neighbors(p).Any(n => board[n].Terrain == CellType.Monster))
                    yield return At(-1, p);
        }
    }
}
