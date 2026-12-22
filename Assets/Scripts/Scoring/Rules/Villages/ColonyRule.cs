using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public class ColonyRule : VillageScoringRule
    {
        private const string RULE_NAME = "scoring.colony";
        private const string RULE_DESCRIPTION = @"scoring.colony.description";

        public ColonyRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        public override int CalculateScore(GridManager gridManager)
        {
            var points = 0;

            var villageClusters = GetClusters(gridManager, CellType.Village);
            points += villageClusters
                .Where(cluster => cluster.Count >= 6)
                .Count() * 8;


            Debug.Log($"Points for rule \"{RULE_NAME}\": {points}");
            return points;
        }
    }
}
