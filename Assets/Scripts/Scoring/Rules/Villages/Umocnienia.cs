using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public class Umocnienia : VillageScoringRule
    {
        private const string RULE_NAME = "Umocnienia";
        private const string RULE_DESCRIPTION = "Zdobądź 2 punkty za każdy obszar wioski w drugim co do wielkości klastrze obszarów wioski.";
        public Umocnienia() : base(RULE_NAME, RULE_DESCRIPTION)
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
