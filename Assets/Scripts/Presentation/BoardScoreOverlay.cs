using Kartografowie.Assets.Scripts.Scoring.Core;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class BoardScoreOverlay
    {
        private readonly RectTransform square;
        private readonly DeskStyle style;
        private readonly CanvasGroup group;
        private readonly ScoreOutline graphic;
        private ScoreBreakdown current;
        private bool values;
        private Vector2 size;

        public BoardScoreOverlay(RectTransform target, DeskStyle theme)
        {
            square = target;
            style = theme;
            graphic = DeskElements.Add<ScoreOutline>(target.parent, "BoardScore", .5f, .5f, 0, 0);
            graphic.Configure(theme);
            graphic.transform.SetSiblingIndex(target.GetSiblingIndex() + 1);
            group = graphic.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = group.interactable = false;
            Clear();
        }

        public void Show(ScoreBreakdown score, bool showValues)
        {
            if (current == score && values == showValues) return;
            current = score;
            values = showValues;
            graphic.gameObject.SetActive(true);
            group.alpha = 0;
            Draw();
        }

        public void Clear()
        {
            current = null;
            graphic.gameObject.SetActive(false);
        }

        public void Tick()
        {
            if (current == null) return;
            if (size != square.rect.size) Draw();
            if (group.alpha < 1)
                group.alpha = style.transition <= 0 ? 1 : Mathf.MoveTowards(group.alpha, 1, Time.unscaledDeltaTime / style.transition);
            var center = square.TransformPoint(square.rect.center);
            if (graphic.rectTransform.position != center) graphic.rectTransform.position = center;
        }

        private void Draw()
        {
            size = square.rect.size;
            var rect = graphic.rectTransform;
            rect.sizeDelta = size;
            rect.position = square.TransformPoint(square.rect.center);
            var step = Vector2.one * (Mathf.Min(size.x, size.y) / 11);
            graphic.Show(current, -5 * step, step, style, values && current.Contributions.Count <= style.labelLimit);
        }
    }
}
