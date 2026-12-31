using System.Collections.Generic;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.General;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    public sealed class MoveForecast
    {
        private readonly List<Vector2Int> cells = new();
        private readonly List<Vector2Int> last = new();
        private readonly ScoreManager scores;
        private (int revision, Seasons season, CellType terrain, bool bonus, bool ruins) key;
        private int? delta;

        public MoveForecast(ScoreManager source) => scores = source;

        public int? Read(ShapePreview shape, Seasons season)
        {
            if (!shape.TryFootprint(cells, out bool bonus)) return null;
            var input = (scores.BoardRevision, season, shape.SelectedTerrain, bonus, shape.RequiresRuins);
            if (input == key && last.Count == cells.Count)
            {
                int i = 0;
                while (i < cells.Count && cells[i] == last[i]) i++;
                if (i == cells.Count) return delta;
            }
            key = input;
            last.Clear();
            last.AddRange(cells);
            delta = shape.LegalPreview ? scores.Simulate(season, cells, shape.SelectedTerrain, bonus) : null;
            return delta;
        }
    }
}
