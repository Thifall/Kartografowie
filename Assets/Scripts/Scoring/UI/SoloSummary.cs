using Kartografowie.Assets.Scripts.Scoring.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public static class SoloSummary
    {
        public static void Show(TextMeshProUGUI source, SoloResult result)
        {
            var parent = source.canvas.rootCanvas.transform;
            var panel = new GameObject("SoloSummary", typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = (RectTransform)panel.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(.265f, .25f);
            rect.anchorMax = new Vector2(.735f, .75f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var background = panel.GetComponent<Image>();
            background.color = new Color(1f, .954f, .81f, 1f);
            var button = panel.GetComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() => Object.Destroy(panel));

            var text = new GameObject("Result", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            text.rectTransform.SetParent(rect, false);
            text.rectTransform.anchorMin = new Vector2(.04f, .06f);
            text.rectTransform.anchorMax = new Vector2(.96f, .94f);
            text.rectTransform.offsetMin = text.rectTransform.offsetMax = Vector2.zero;
            text.font = source.font;
            text.enableAutoSizing = true;
            text.fontSizeMin = 10;
            text.fontSizeMax = 43;
            text.alignment = TextAlignmentOptions.Center;
            text.faceColor = Color.white;
            text.color = new Color(.12f, .16f, .21f);
            text.lineSpacing = 10;
            text.raycastTarget = false;
            text.text = $"<b>{result.Title}</b>\n<size=75%>Suma sezonów: {result.Total}    Korekta: -{result.Deduction}</size>\n" +
                        $"<color=#855312><b>Wynik solo: {result.Rating}</b></color>\n<size=55%>Kliknij, aby wrócić do mapy</size>";
        }
    }
}
