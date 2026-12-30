using System.Linq;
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
        private readonly TextMeshProUGUI caption;
        private Edicts? pending, visible;
        private float deadline;
        private int revision;
        private Seasons season;
        private TutorialStep? lesson;
        public bool Pinned { get; private set; }
        public bool InspectingMonsters => Pinned && visible == Edicts.Monsters;
        public bool Locked => Pinned && !SessionConfig.Assisted;

        public ScoreInspector(ScoreManager manager, RectTransform square, DeskStyle theme)
        {
            scores = manager;
            style = theme;
            overlay = new BoardScoreOverlay(square, theme);
            caption = DeskElements.Label(square.parent, theme, "ScoreCalculation", .03f, .01f, .94f, .06f, "");
            caption.gameObject.SetActive(false);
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
            caption.gameObject.SetActive(Pinned);
            if (!Pinned) return;
            var parts = score.Contributions.GroupBy(c => c.Points)
                .Select(g => $"{g.Count()} × ({g.Key})");
            string terms = string.Join(" + ", parts);
            caption.text = (terms.Length > 0 ? terms + " = " : "") + GameText.Format("game.points", score.Total);
        }

        public void Clear()
        {
            pending = visible = null;
            Pinned = false;
            caption.gameObject.SetActive(false);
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
