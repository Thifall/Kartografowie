using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters
{
    public class ZlotySpichlerz : PlainsAndWatersScoringRule
    {
        private const string RULE_NAME = "Złoty Spichlerz";
        private const string RULE_DESCRIPTION = @"Zdobądź 1 punkt za każdy obszar wody sąsiadujący z obszarem ruin
                                                  Zdobądź 3 punkty za każdy obszar pola na obszarze ruin";

        public ZlotySpichlerz() : base(RULE_NAME, RULE_DESCRIPTION)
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
