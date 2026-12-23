using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public class FortificationsRule : VillageScoringRule
    {
        private const string RULE_NAME = "scoring.fortifications";
        private const string RULE_DESCRIPTION = "scoring.fortifications.description";
        public FortificationsRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        public override int CalculateScore(GridManager gridManager)
        {
            return 2 * GetClusters(gridManager, CellType.Village)
                .Select(cluster => cluster.Count)
                .OrderByDescending(size => size)
                .Skip(1).FirstOrDefault();
        }
    }
}
