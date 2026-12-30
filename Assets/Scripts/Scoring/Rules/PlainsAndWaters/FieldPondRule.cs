using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters
{
    public class FieldPondRule : PlainsAndWatersScoringRule
    {
        private const string RULE_NAME = "scoring.field_pond";
        private const string RULE_DESCRIPTION = @"scoring.field_pond.description";

        public FieldPondRule() : base(RULE_NAME, RULE_DESCRIPTION)
        {
        }

        protected override IEnumerable<ScoreContribution> Collect(ScoringBoard board)
        {
            foreach (var p in board.Positions)
            {
                var terrain = board[p].Terrain;
                if (terrain != CellType.Field && terrain != CellType.Water) continue;
                var other = terrain == CellType.Field ? CellType.Water : CellType.Field;
                if (board.Neighbors(p).Any(n => board[n].Terrain == other))
                    yield return At(1, p);
            }
        }
    }
}
