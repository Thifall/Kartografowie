using System.Collections.Generic;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.General;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    internal sealed class BoardAppearance
    {
        private readonly List<(GridCell cell, SpriteRenderer tile)> ruins = new();
        private static readonly Color Empty = DeskStyle.Tint("F4DEB8");
        private static readonly Color Highlight = DeskStyle.Tint("F6BA46");

        public BoardAppearance(GridManager grid)
        {
            foreach (var cell in grid.GetAvailableEmptySquares())
            {
                var tile = cell.GetComponent<SpriteRenderer>();
                tile.color = Empty;
                if (cell.HasRuins) ruins.Add((cell, tile));
            }
        }

        public void Refresh(bool requiresRuins)
        {
            foreach (var (cell, tile) in ruins)
                if (cell.CurrentCellType == CellType.Default)
                    tile.color = requiresRuins ? Highlight : Empty;
        }
    }
}
