using System.Collections.Generic;
using UnityEngine.UI;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    internal sealed class ScoreInspector
    {
        private readonly ScoreManager scores;
        private readonly BoardScoreOverlay overlay;
        private readonly DeskStyle style;
        private readonly Dictionary<Edicts, EdictCard> cards = new();
        private readonly Image headerPanel;
        private readonly TextMeshProUGUI caption, total;
        private Edicts? pending, visible;
        private float deadline;
        private int revision;
        private Seasons season;
        private TutorialStep? lesson;
        public bool Pinned { get; private set; }
        public bool InspectingMonsters => Pinned && visible == Edicts.Monsters;
        public bool Locked => Pinned && !SessionConfig.Assisted;

        public ScoreInspector(ScoreManager manager, RectTransform square, DeskStyle theme, EdictCard[] edicts, RectTransform titleArea)
        {
            scores = manager;
            style = theme;
            overlay = new BoardScoreOverlay(square, theme);
            foreach (var card in edicts) cards.Add(card.Slot, card);
            // The title strip is directly below the counters and outside the map.
            headerPanel = DeskElements.Add<Image>(titleArea, "HeaderScore", 0, 0, 1, 1);
            headerPanel.color = style.scoreBacking;
            caption = DeskElements.Label(headerPanel.transform, theme, "Sources", .03f, .34f, .94f, .61f, "");
            total = DeskElements.Label(headerPanel.transform, theme, "ScoreTotal", .03f, .03f, .94f, .31f, "");
            caption.color = total.color = style.text;
            total.fontStyle = FontStyles.Bold;
            headerPanel.gameObject.SetActive(false);
        }

        public void Enter(Edicts key)
        {
            if (Pinned) return;
            pending = key;
            deadline = Time.unscaledTime + style.hoverDelay;
        }

        public void Leave(Edicts key)
        {
            if (pending == key) pending = null;
            if (!Pinned && visible == key) Clear();
        }

        public void Toggle(Edicts key, Seasons current)
        {
            bool close = Pinned && visible == key;
            Clear();
            if (close) return;
            season = current;
            Pinned = true;
            Show(key);
        }

        private void Show(Edicts key)
        {
            if (!scores.Preview(season).TryGetValue(key, out var score)) { Clear(); return; }
            visible = key;
            revision = scores.BoardRevision;
            overlay.Show(score, Pinned || SessionConfig.Assisted);
            if (!Pinned) return;
            var terms = ScoreDetails.Describe(score, scores.PreviewBoard);
            if (cards.TryGetValue(key, out var card))
            {
                card.ShowCalculation(terms, score.Total);
                return;
            }
            caption.text = terms;
            total.text = GameText.Get(score.RuleKey) + "   " + GameText.Format("game.points", score.Total);
            headerPanel.gameObject.SetActive(true);
            headerPanel.transform.SetAsLastSibling();
        }

        public void Clear()
        {
            if (visible.HasValue && cards.TryGetValue(visible.Value, out var card)) card.HideCalculation();
            pending = visible = null;
            Pinned = false;
            headerPanel.gameObject.SetActive(false);
            overlay.Clear();
        }

        public void Tick(Seasons current, TutorialStep? step, bool blocked)
        {
            if (!visible.HasValue && !pending.HasValue && current == season && step == lesson) return;
            if (blocked || current != season || step != lesson || (visible.HasValue && revision != scores.BoardRevision))
            {
                if (!blocked && Pinned && SessionConfig.Assisted && current == season && step == lesson && visible.HasValue)
                {
                    Show(visible.Value);
                    return;
                }
                if (visible.HasValue || pending.HasValue) Clear();
                season = current;
                lesson = step;
                return;
            }
            if (pending.HasValue && Time.unscaledTime >= deadline)
            {
                Show(pending.Value);
                pending = null;
            }
            overlay.Tick();
        }
    }
}
