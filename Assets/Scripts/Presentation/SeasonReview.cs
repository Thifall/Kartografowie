using System;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    internal sealed class SeasonReview
    {
        private readonly ScoreManager scores;
        private readonly DeskStyle style;
        private readonly Transform root;
        private readonly Action close;
        private readonly List<Image> tiles = new();
        private readonly List<Image> icons = new();
        private readonly List<Image> ruins = new();
        private readonly Button[] sources = new Button[4];
        private Image screen;
        private RectTransform map;
        private ScoreOutline outline;
        private TextMeshProUGUI title, details;
        private SeasonSnapshot snapshot;
        private Edicts selected;
        private Vector2 lastSize;
        public bool Open => screen && screen.gameObject.activeSelf;

        public SeasonReview(Transform parent, ScoreManager manager, DeskStyle theme, Action onClose)
        {
            root = parent;
            scores = manager;
            style = theme;
            close = onClose;
        }

        private void Create()
        {
            screen = DeskElements.Add<Image>(root, "SeasonReview", 0, 0, 1, 1);
            screen.color = style.text;
            screen.raycastTarget = true;
            title = DeskElements.Label(screen.transform, style, "Season", .04f, .88f, .92f, .1f, "");
            map = DeskElements.Add<Image>(screen.transform, "Snapshot", .02f, .05f, .6f, .8f).rectTransform;
            map.GetComponent<Image>().color = style.normal;
            for (int i = 0; i < 121; i++)
            {
                var cell = DeskElements.Add<Image>(map, "Cell", .5f, .5f, 0, 0);
                tiles.Add(cell);
                icons.Add(DeskElements.Add<Image>(cell.transform, "Icon", .07f, .07f, .86f, .86f));
                var ruin = DeskElements.Add<Image>(cell.transform, "Ruin", .64f, .64f, .25f, .25f);
                ruin.color = style.pressed;
                ruin.transform.localRotation = Quaternion.Euler(0, 0, 45);
                ruins.Add(ruin);
            }
            outline = DeskElements.Add<ScoreOutline>(map, "ScoreOutline", 0, 0, 1, 1);
            outline.Configure(style);
            for (int i = 0; i < sources.Length; i++)
                sources[i] = DeskElements.Button(screen.transform, style, "Source" + i, .65f,
                    .72f - i * .112f, .32f, .096f, "", () => { });
            details = DeskElements.Label(screen.transform, style, "Calculation", .65f, .21f, .32f, .15f, "");
            DeskElements.Button(screen.transform, style, "Back", .65f, .07f, .32f, .1f,
                GameText.Get("actions.back"), () => close());
        }

        public void Show(SeasonSnapshot saved, Edicts key)
        {
            if (!screen) Create();
            screen.gameObject.SetActive(true);
            screen.transform.SetAsLastSibling();
            snapshot = saved;
            title.text = GameText.Season((int)saved.Season) + "     " + GameText.Format("game.points", saved.Total);
            int i = 0;
            foreach (var p in saved.Board.Positions)
            {
                var cell = saved.Board[p];
                tiles[i].color = cell.Occupied ? Generals.CellTypeColors[cell.Terrain] : style.inactiveFrame;
                icons[i].enabled = Generals.CellTypeIcons.TryGetValue(cell.Terrain, out var sprite);
                icons[i].sprite = sprite;
                ruins[i++].enabled = cell.HasRuins;
            }
            i = 0;
            foreach (var slot in scores.Context.ActiveEdicts(saved.Season).Concat(new[] { Edicts.Coins, Edicts.Monsters }))
            {
                var button = sources[i++];
                var award = saved.Scores[slot];
                button.GetComponentInChildren<TMP_Text>().text = GameText.Get(award.RuleKey) + "   " + award.Total;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => Select(slot));
            }
            Select(key);
        }

        private void Select(Edicts key)
        {
            selected = key;
            var score = snapshot.Scores[key];
            var parts = score.Contributions.GroupBy(c => c.Points).Select(g => $"{g.Count()} × ({g.Key})");
            details.text = GameText.Get(score.RuleKey) + "\n" + string.Join(" + ", parts) +
                (score.Contributions.Count > 0 ? " = " : "") + GameText.Format("game.points", score.Total);
            lastSize = Vector2.zero;
            Resize();
        }

        public void Resize()
        {
            if (!Open || map.rect.size == lastSize) return;
            lastSize = map.rect.size;
            float side = Mathf.Min(lastSize.x, lastSize.y) / 11.2f;
            int index = 0;
            foreach (var p in snapshot.Board.Positions)
            {
                var rect = tiles[index++].rectTransform;
                rect.sizeDelta = Vector2.one * (side - 1);
                rect.anchoredPosition = (Vector2)(p - snapshot.Board.Min - new Vector2Int(5, 5)) * side;
            }
            var award = snapshot.Scores[selected];
            outline.Show(award, -(new Vector2(5, 5) + snapshot.Board.Min) * side, Vector2.one * side,
                style, award.Contributions.Count <= style.labelLimit);
        }

        public void Hide() => screen.gameObject.SetActive(false);
    }
}
