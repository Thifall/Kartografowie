using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters
{
    public class DolinaMagow : PlainsAndWatersScoringRule
    {
        private const string RULE_NAME = "Dolina Magów";
        private const string RULE_DESCRIPTION = @"Zdobądź 2 punkty za każdy obszar wody sąsiadujący z obszarem gór.
                                                  Zdobądź 1 punkt za każdy obszar pola sąsiadujący z obszarem gór.";
        public DolinaMagow() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        public override int CalculateScore(GridManager gridManager)
        {
            var mountains = gridManager.GetSquares(c => c.CurrentCellType == CellType.Mountain);
            return gridManager.GetSquares(c => c.CurrentCellType == CellType.Field || c.CurrentCellType == CellType.Water)
                .Where(pair => Generals.Directions.Any(d => mountains.ContainsKey(pair.Key + d)))
                .Sum(pair => pair.Value.CurrentCellType == CellType.Water ? 2 : 1);
        }
    }
}
