using UnityEngine;
using Kartografowie.General;

namespace Kartografowie.Shapes
{
    public sealed class ShapeMove
    {
        public ShapeOption Option { get; private set; }
        public CellType Terrain { get; set; }
        public ShapePose Pose { get; private set; }
        public bool Visible { get; private set; }

        public void Select(ShapeOption option)
        {
            Option = option;
            Pose = default;
            Visible = false;
        }

        public void Point(Vector2Int cursor, bool visible)
        {
            Pose = Pose.At(cursor);
            Visible = visible;
        }

        public void Rotate(bool clockwise) => Pose = Pose.Rotate(clockwise);
        public void Flip() => Pose = Pose.Flip();
        public Vector2Int Cell(int index)
        {
            var definition = Option.Definition;
            return Pose.Map(definition.Cells[index], definition.Pivot);
        }
    }
}
