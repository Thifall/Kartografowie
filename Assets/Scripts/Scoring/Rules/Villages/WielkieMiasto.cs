using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.Villages
{
    public class WielkieMiasto : VillageScoringRule
    {
        private const string RULE_NAME = "scoring.great_city";
        private const string RULE_DESCRIPTION = "scoring.great_city.description";
        public WielkieMiasto() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        public override int CalculateScore(GridManager gridManager)
        {
            var points = 0;

            var clusters = GetClusters(gridManager, CellType.Village).OrderByDescending(c => c.Count).ToList(); //wszystkie klastry od największego do najmniejszego
            var mountainSquares = gridManager.GetSquares(c => c.CurrentCellType == CellType.Mountain);


            if (clusters.Count() == 0)
            {
                Debug.Log("No clusters found for scoring.");
                return points;
            }

            var found = false;
            while (!found && clusters.Count() > 0)
            {
                var currentCluster = clusters.First();
                var touchesMountain = currentCluster.Any(c =>
                    mountainSquares.ContainsKey(c.GridPosition + Vector2Int.up) ||
                    mountainSquares.ContainsKey(c.GridPosition + Vector2Int.down) ||
                    mountainSquares.ContainsKey(c.GridPosition + Vector2Int.left) ||
                    mountainSquares.ContainsKey(c.GridPosition + Vector2Int.right));

                if (touchesMountain)
                {
                    Debug.Log($"Cluster at {currentCluster.First().GridPosition} is adjacent to mountains, skipping scoring.");
                }
                else {                     // Dodaj punkty za ten klaster
                    points += currentCluster.Count;
                    found = true;
                    Debug.Log($"Scoring cluster at {currentCluster.First().GridPosition} with {currentCluster.Count} points.");
                }

                clusters.RemoveAt(0); //usuwamy sprawdzony klaster
            }

            Debug.Log($"Punkty za regułę \"{RULE_NAME}\": {points}");
            return points;
        }
    }
}
