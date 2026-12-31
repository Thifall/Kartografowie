using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.TestsEditorMode
{
    // Frozen child order, offsets and empty 11x11 board results from f7e6198.
    internal static class ShapeBaseline
    {
        internal static readonly Dictionary<string, Vector2Int[]> Sources = new()
        {
            ["Shape_Clump"] = new[] { new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(-1, 0) },
            ["Shape_Cross"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, -1), new Vector2Int(0, 1), new Vector2Int(-1, 0) },
            ["Shape_double_two_stack_split"] = new[] { new Vector2Int(1, 1), new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(-1, 1) },
            ["Shape_Four_Stack"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(-2, 0) },
            ["Shape_L"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(0, 2) },
            ["Shape_L_Extended"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(0, 1), new Vector2Int(0, 2) },
            ["Shape_L_Small"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) },
            ["Shape_Single"] = new[] { new Vector2Int(0, 0) },
            ["Shape_Squigly"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, -1), new Vector2Int(0, 1), new Vector2Int(-1, 1) },
            ["Shape_Three_Diagonal"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 1), new Vector2Int(-1, -1) },
            ["Shape_Three_Stack"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 0) },
            ["Shape_Threeway_Extended"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(0, 2), new Vector2Int(-1, 0) },
            ["Shape_Threeway_Short"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(-1, 0) },
            ["Shape_Threeway_Short_Enemy"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(-1, 0) },
            ["Shape_Two_Diagonal"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 1) },
            ["Shape_Two_Stack"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0) },
            ["Shape_U"] = new[] { new Vector2Int(0, 1), new Vector2Int(-1, 1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(-1, 0) },
            ["Shape_Z"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, -1), new Vector2Int(0, 1) },
            ["Shape_Z_Extended"] = new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, -1), new Vector2Int(0, 1), new Vector2Int(0, 2) },
        };

        internal static readonly Dictionary<string, Vector2Int[]> Ambushes = new()
        {
            ["BugbearAssault"] = new[] { new Vector2Int(10, 10), new Vector2Int(10, 9), new Vector2Int(8, 9), new Vector2Int(8, 10) },
            ["GnollRaid"] = new[] { new Vector2Int(1, 10), new Vector2Int(0, 10), new Vector2Int(2, 9), new Vector2Int(2, 10), new Vector2Int(0, 9) },
            ["GoblinAttack"] = new[] { new Vector2Int(9, 1), new Vector2Int(10, 2), new Vector2Int(8, 0) },
            ["KoboldCharge"] = new[] { new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(1, 1), new Vector2Int(0, 0) },
        };

        // Explicit expectations for input sequences, independent of production pose math.
        internal static Vector2Int[] Expected(string source, string keys, Vector2Int cursor)
        {
            return Sources[source].Select(p => cursor + (keys switch
            {
                "" => p,
                "R" => new Vector2Int(-p.y, p.x),
                "RR" => -p,
                "RRR" => new Vector2Int(p.y, -p.x),
                "F" => new Vector2Int(-p.x, p.y),
                "FR" => new Vector2Int(-p.y, -p.x),
                "FRR" => new Vector2Int(p.x, -p.y),
                "FRRR" or "RF" => new Vector2Int(p.y, p.x),
                _ => throw new System.ArgumentException(keys)
            })).ToArray();
        }
    }
}
