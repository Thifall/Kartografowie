using UnityEngine;

namespace Kartografowie.Shapes
{
    // Canonical order: translate to pivot, reflect horizontally, turn left, translate to cursor.
    public readonly struct ShapePose
    {
        public Vector2Int Position { get; }
        public int QuarterTurns { get; }
        public bool Mirrored { get; }

        public ShapePose(Vector2Int position, int quarterTurns = 0, bool mirrored = false)
        {
            Position = position;
            QuarterTurns = quarterTurns & 3;
            Mirrored = mirrored;
        }

        public ShapePose At(Vector2Int cursor) => new(cursor, QuarterTurns, Mirrored);
        public ShapePose Rotate(bool clockwise = false) =>
            new(Position, QuarterTurns + (clockwise ? -1 : 1), Mirrored);

        // Reflecting in board space reverses the previous turns.
        public ShapePose Flip() => new(Position, -QuarterTurns, !Mirrored);

        public Vector2Int Map(Vector2Int cell, Vector2Int pivot)
        {
            var p = cell - pivot;
            if (Mirrored) p.x = -p.x;
            for (int i = 0; i < QuarterTurns; i++) p = new Vector2Int(-p.y, p.x);
            return Position + p;
        }
    }
}
