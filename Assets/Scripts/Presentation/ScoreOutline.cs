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
        private readonly List<TextMeshProUGUI> labels = new();
        private readonly List<(Vector2 from, Vector2 to, bool negative)> strokes = new();

        public void Configure(DeskStyle style)
        {
            thickness = style.lineWidth;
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
                var anchor = award.Geometry == ScoreGeometry.Column
                    ? Center(award.Cells[award.Cells.Count - 1]) : first;
                var label = Label(used++);
                label.font = style.font;
                if (style.labelMaterial) label.fontSharedMaterial = style.labelMaterial;
                label.fontSize = Mathf.Clamp(Mathf.Abs(step.y) * .36f, 10, 24);
                label.color = negative ? penalty : color;
                label.text = award.Points.ToString("+0;-0;0");
                label.rectTransform.localPosition = anchor;
                label.gameObject.SetActive(true);
            }
            for (int i = used; i < labels.Count; i++) labels[i].gameObject.SetActive(false);
            SetVerticesDirty();
        }

        private TextMeshProUGUI Label(int index)
        {
            if (index < labels.Count) return labels[index];
            var go = new GameObject("ScoreValue", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var label = go.AddComponent<TextMeshProUGUI>();
            label.raycastTarget = false;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            labels.Add(label);
            return label;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            foreach (var (from, to, negative) in strokes)
            {
                var direction = (to - from).normalized;
                var offset = new Vector2(-direction.y, direction.x) * (thickness * .5f);
                if (negative)
                {
                    Stroke(mesh, from, Vector2.Lerp(from, to, .4f), offset, penalty);
                    Stroke(mesh, Vector2.Lerp(from, to, .6f), to, offset, penalty);
                }
                else Stroke(mesh, from, to, offset, color);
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
