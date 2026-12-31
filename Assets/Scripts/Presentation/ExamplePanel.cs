using System.Collections.Generic;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    internal static class DeskElements
    {
        public static T Add<T>(Transform parent, string name, float x, float y, float w, float h)
            where T : Component
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(x, y);
            rect.anchorMax = new Vector2(x + w, y + h);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var view = rect.gameObject.AddComponent<T>();
            if (view is Graphic graphic) graphic.raycastTarget = false;
            return view;
        }

        public static TextMeshProUGUI Label(Transform parent, DeskStyle style, string name,
            float x, float y, float w, float h, string text)
        {
            var label = Add<TextMeshProUGUI>(parent, name, x, y, w, h);
            label.font = style.font;
            if (style.labelMaterial) label.fontSharedMaterial = style.labelMaterial;
            label.alignment = TextAlignmentOptions.Center;
            label.color = style.normal;
            label.enableAutoSizing = true;
            label.fontSizeMin = 8;
            label.fontSizeMax = style.labelSize;
            label.text = text;
            return label;
        }

        public static Button Button(Transform parent, DeskStyle style, string name,
            float x, float y, float w, float h, string text, UnityEngine.Events.UnityAction click)
        {
            var bg = Add<Image>(parent, name, x, y, w, h);
            bg.color = style.normal;
            bg.raycastTarget = true;
            var label = Label(bg.transform, style, "Caption", .04f, .04f, .92f, .92f, text);
            label.color = style.text;
            var button = bg.gameObject.AddComponent<Button>();
            button.targetGraphic = bg;
            button.onClick.AddListener(click);
            return button;
        }
    }

    internal sealed class ExamplePanel
    {
        private readonly Image panel;
        private readonly DeskStyle style;
        private readonly TextMeshProUGUI points;
        private readonly ScoreOutline outline;
        private readonly List<Image> tiles = new();
        private readonly List<Image> icons = new();
        private readonly List<Image> ruins = new();
        private ScoringBoard board;
        private ScoreBreakdown score;
        private RectInt crop;
        private Vector2 lastSize;

        public ExamplePanel(Transform parent, DeskStyle theme, UnityEngine.Events.UnityAction close)
        {
            style = theme;
            panel = DeskElements.Add<Image>(parent, "Example", .012f, .02f, .976f, .64f);
            panel.color = style.text;
            points = DeskElements.Label(panel.transform, theme, "Points", .71f, .53f, .28f, .42f, "");
            DeskElements.Button(panel.transform, theme, "Back", .71f, .07f, .28f, .4f,
                GameText.Get("actions.back"), close);
            outline = DeskElements.Add<ScoreOutline>(panel.transform, "Outline", 0, 0, 1, 1);
            outline.color = theme.normal;
        }

        public void Hide() => panel.gameObject.SetActive(false);

        public void Show(ScoringExample example)
        {
            panel.gameObject.SetActive(true);
            board = example.BuildBoard();
            score = example.Evaluate();
            crop = example.Crop;
            points.text = GameText.Format("game.points", score.Total);
            lastSize = Vector2.zero;
            Layout();
        }

        public void Layout()
        {
            var size = panel.rectTransform.rect.size;
            if (size == lastSize) return;
            lastSize = size;
            float side = Mathf.Min(size.x * .66f / crop.width, size.y * .90f / crop.height);
            var first = new Vector2(-size.x * .15f, 0) - (Vector2)(crop.size - Vector2Int.one) * (side / 2);
            var origin = first - (Vector2)crop.min * side;
            int index = 0;
            foreach (var p in crop.allPositionsWithin)
            {
                if (index == tiles.Count)
                {
                    var tile = DeskElements.Add<Image>(panel.transform, "Terrain", .5f, .5f, 0, 0);
                    tiles.Add(tile);
                    icons.Add(DeskElements.Add<Image>(tile.transform, "Icon", .07f, .07f, .86f, .86f));
                    var ruin = DeskElements.Add<Image>(tile.transform, "Ruin", .60f, .60f, .32f, .32f);
                    ruin.color = style.pressed;
                    ruin.transform.localRotation = Quaternion.Euler(0, 0, 45);
                    ruins.Add(ruin);
                }
                var cell = board[p];
                var image = tiles[index];
                image.gameObject.SetActive(true);
                image.rectTransform.sizeDelta = Vector2.one * (side * .93f);
                image.rectTransform.anchoredPosition = origin + (Vector2)p * side;
                image.color = cell.Occupied ? Generals.CellTypeColors[cell.Terrain] : style.inactiveFrame;
                icons[index].enabled = Generals.CellTypeIcons.TryGetValue(cell.Terrain, out var sprite);
                icons[index].sprite = sprite;
                ruins[index].enabled = cell.HasRuins;
                index++;
            }
            for (; index < tiles.Count; index++) tiles[index].gameObject.SetActive(false);
            outline.transform.SetAsLastSibling();
            outline.Show(score, origin, Vector2.one * side, style, false);
        }
    }
}
