using Kartografowie.Assets.Scripts.Grid.Runtime;

namespace Kartografowie.Shapes
{
    public static class ShapeLegality
    {
        public static bool CanPlace(GridManager grid, ShapeMove move, bool requiresRuins)
        {
            var definition = move.Option?.Definition;
            if (!definition || definition.Cells.Count == 0) return false;
            bool covered = false;
            for (int i = 0; i < definition.Cells.Count; i++)
            {
                var point = move.Cell(i);
                if (grid.IsSquareRestricted(point)) return false;
                if (requiresRuins && grid.TryGetCell(point, out var cell)) covered |= cell.HasRuins;
            }
            return !requiresRuins || covered;
        }
    }
}
