using System.Collections.Generic;
using Kartografowie.Assets.Scripts.Scoring.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ScoreOutline : MaskableGraphic
    {
        private static readonly Vector2Int[] Sides =
            { Vector2Int.down, Vector2Int.right, Vector2Int.up, Vector2Int.left };

        [SerializeField] private Color penalty = new Color32(185, 49, 42, 255);
        [SerializeField, Min(1)] private float thickness = 2;
        private Color backing = new Color32(56, 37, 27, 255);
        private float border = 2;
        private float cellSize;
        private readonly List<(Image badge, TextMeshProUGUI label)> labels = new();
        private readonly List<(Vector2 from, Vector2 to, bool negative)> strokes = new();

        public void Configure(DeskStyle style)
        {
            thickness = style.lineWidth;
            backing = style.scoreBacking;
            border = style.backingWidth;
            color = style.scoreLine;
            penalty = style.scorePenalty;
        }

        public int SegmentCount => strokes.Count;

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
        }

        // Coordinates are local to this graphic. Origin is the center of map cell (0,0).
        public void Show(ScoreBreakdown score, Vector2 origin, Vector2 step, DeskStyle style, bool values)
        {
            raycastTarget = false;
            strokes.Clear();
            cellSize = Mathf.Min(Mathf.Abs(step.x), Mathf.Abs(step.y));
            int used = 0;
            var members = new HashSet<Vector2Int>();
            foreach (var award in score.Contributions)
            {
                if (award.Cells.Count == 0) continue;
                bool negative = award.Points < 0;
                Vector2 Center(Vector2Int p) => origin + Vector2.Scale(p, step);
                var first = Center(award.Cells[0]);
                if (award.Geometry == ScoreGeometry.Diagonal && award.Cells.Count > 1)
                {
                    strokes.Add((first, Center(award.Cells[award.Cells.Count - 1]), negative));
                }
                else
                {
                    members.Clear();
                    members.UnionWith(award.Cells);
                    foreach (var p in award.Cells)
                    foreach (var side in Sides)
                    {
                        if (members.Contains(p + side)) continue;
                        var middle = Center(p) + Vector2.Scale(side, step) * .5f;
                        var half = Vector2.Scale(new Vector2(-side.y, side.x), step) * .5f;
                        strokes.Add((middle - half, middle + half, negative));
                    }
                }
                if (!values) continue;
                // Individual edict awards stay visible. Monster penalties also use Cell.
                bool individualAward = award.Geometry == ScoreGeometry.Cell && award.Points > 0;
                if (!individualAward && score.Contributions.Count > style.labelLimit) continue;
                var anchor = award.Geometry == ScoreGeometry.Column
                    ? Center(award.Cells[award.Cells.Count - 1]) : first;
                var (badge, label) = Label(used++);
                badge.color = backing;
                badge.rectTransform.localPosition = anchor;
                badge.rectTransform.sizeDelta = new Vector2(.88f, .52f) * cellSize;
                badge.gameObject.SetActive(true);
                label.font = style.font;
                if (style.labelMaterial) label.fontSharedMaterial = style.labelMaterial;
                label.enableAutoSizing = true;
                label.fontSizeMin = 6;
                label.fontSizeMax = Mathf.Clamp(cellSize * .38f, 10, 24);
                label.color = negative ? penalty : color;
                label.text = award.Points.ToString("+0;-0;0");
            }
            for (int i = used; i < labels.Count; i++) labels[i].badge.gameObject.SetActive(false);
            SetVerticesDirty();
        }

        private (Image, TextMeshProUGUI) Label(int index)
        {
            if (index < labels.Count) return labels[index];
            var badge = DeskElements.Add<Image>(transform, "ScoreBadge", .5f, .5f, 0, 0);
            var label = DeskElements.Add<TextMeshProUGUI>(badge.transform, "ScoreValue", 0, 0, 1, 1);
            label.raycastTarget = false;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            labels.Add((badge, label));
            return labels[index];
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            // Draw all underlays first so intersections cannot cut through a light stroke.
            float scale = Mathf.Min(1, cellSize * .25f / (thickness + 2 * border));
            DrawLayer(mesh, (thickness + 2 * border) * scale, true);
            DrawLayer(mesh, thickness * scale, false);
        }

        private void DrawLayer(VertexHelper mesh, float width, bool underlay)
        {
            foreach (var (from, to, negative) in strokes)
            {
                var direction = (to - from).normalized;
                var offset = new Vector2(-direction.y, direction.x) * (width * .5f);
                var cap = direction * (width * .5f);
                var tint = underlay ? backing : negative ? penalty : color;
                if (negative)
                {
                    Stroke(mesh, from - cap, Vector2.Lerp(from, to, .4f), offset, tint);
                    Stroke(mesh, Vector2.Lerp(from, to, .6f), to + cap, offset, tint);
                }
                else Stroke(mesh, from - cap, to + cap, offset, tint);
            }
        }

        private static void Stroke(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 offset, Color32 tint)
        {
            int i = mesh.currentVertCount;
            mesh.AddVert(a - offset, tint, Vector2.zero);
            mesh.AddVert(a + offset, tint, Vector2.zero);
            mesh.AddVert(b + offset, tint, Vector2.zero);
            mesh.AddVert(b - offset, tint, Vector2.zero);
            mesh.AddTriangle(i, i + 1, i + 2);
            mesh.AddTriangle(i, i + 2, i + 3);
        }
    }
}
