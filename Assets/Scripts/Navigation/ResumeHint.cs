using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.General;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kartografowie
{
    public sealed class ResumeHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        private RectTransform panel;
        private bool hovered, focused;

        public static string Error(SlotStatus status) => GameText.Get(status switch
        {
            SlotStatus.Damaged => "save.damaged",
            SlotStatus.Incompatible => "save.incompatible",
            _ => "save.unavailable"
        });

        public static string Summary(SessionData data) => GameText.Format("save.summary",
            GameText.Season((int)System.Enum.Parse<Seasons>(data.season)), data.elapsed, data.Limit,
            data.score, GameText.Get(data.assisted ? "game.assisted" : "game.classic"));

        public void Bind(DeskStyle style, string text)
        {
            var canvas = GetComponentInParent<Canvas>().rootCanvas;
            var image = DeskElements.Add<Image>(canvas.transform, "ResumeHint", .5f, .5f, 0, 0);
            image.color = style.text;
            panel = image.rectTransform;
            panel.sizeDelta = new Vector2(225, 96);
            DeskElements.Label(panel, style, "Details", .04f, .04f, .92f, .92f, text);
            panel.gameObject.SetActive(false);
        }

        public void OnPointerEnter(PointerEventData e) => hovered = true;
        public void OnPointerExit(PointerEventData e) => hovered = false;
        public void OnSelect(BaseEventData e) => focused = true;
        public void OnDeselect(BaseEventData e) => focused = false;

        private void LateUpdate()
        {
            if (!panel) return;
            bool show = !ModePicker.Open && (hovered || focused);
            panel.gameObject.SetActive(show);
            if (!show) return;
            var parent = (RectTransform)panel.parent;
            var button = (RectTransform)transform;
            var center = parent.InverseTransformPoint(button.TransformPoint(button.rect.center));
            float offset = button.rect.width / 2 + panel.rect.width / 2 + 14;
            float limit = (parent.rect.width - panel.rect.width) / 2;
            float height = (parent.rect.height - panel.rect.height) / 2;
            float x = center.x + offset;
            if (x > limit) x = center.x - offset;
            if (x < -limit) { x = center.x; center.y += panel.rect.height; }
            panel.anchoredPosition = new Vector2(Mathf.Clamp(x, -limit, limit), Mathf.Clamp(center.y, -height, height));
        }
    }
}
