using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters
{
    public class GoldenGranaryRule : PlainsAndWatersScoringRule
    {
        private const string RULE_NAME = "scoring.golden_granary";
        private const string RULE_DESCRIPTION = @"scoring.golden_granary.description";

        public GoldenGranaryRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        public override int CalculateScore(GridManager gridManager)
        {
            var ruins = gridManager.GetSquares(c => c.HasRuins);
            int fields = ruins.Values.Count(c => c.CurrentCellType == CellType.Field);
            int water = gridManager.GetSquares(c => c.CurrentCellType == CellType.Water)
                .Count(pair => Generals.Directions.Any(d => ruins.ContainsKey(pair.Key + d)));
            return 3 * fields + water;
        }
    }
}
