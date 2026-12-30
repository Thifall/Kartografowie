using Kartografowie.Cards;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    internal sealed class TutorialOverlay : System.IDisposable
    {
        private readonly DeckManager _deck;
        private readonly GameObject _panel;
        private readonly TMP_Text _title;
        private readonly TMP_Text _body;
        private readonly Button _target;
        private readonly System.Action _exit;
        private float _continueAfter;

        private readonly Material _material;

        public TutorialOverlay(DeckManager deck, Transform parent, TMP_FontAsset font, Button target, System.Action exit)
        {
            _deck = deck;
            _target = target;
            _exit = exit;
            _material = new Material(font.material);
            _material.SetColor("_FaceColor", Color.white);

            var panel = DeskLayout.Box(parent, "TutorialOverlay", .26f, .32f, .48f, .35f);
            _panel = panel.gameObject;
            var background = _panel.AddComponent<Image>();
            background.color = DeskStyle.Tint("40291F");
            background.raycastTarget = false;
            _title = Label(DeskLayout.Box(panel, "Title", .05f, .06f, .9f, .2f), font, 38, "DAB36B");
            _body = Label(DeskLayout.Box(panel, "Body", .06f, .28f, .88f, .38f), font, 27, "FFF0D0");

            var button = DeskLayout.Box(panel, "ContinueButton", .24f, .72f, .52f, .21f);
            var image = button.gameObject.AddComponent<Image>();
            image.color = DeskStyle.Tint("264933");
            var next = button.gameObject.AddComponent<Button>();
            next.targetGraphic = image;
            next.navigation = new Navigation { mode = Navigation.Mode.None };
            var caption = Label(DeskLayout.Box(button, "Label", .03f, .06f, .94f, .88f), font, 32, "FFF0D0");
            caption.fontStyle = FontStyles.Bold;
            caption.text = GameText.Get("actions.continue");
            next.onClick.AddListener(Continue);
            Refresh();
        }

        private TMP_Text Label(RectTransform rect, TMP_FontAsset font, float size, string color)
        {
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.fontSharedMaterial = _material;
            label.color = DeskStyle.Tint(color);
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 9;
            label.fontSizeMax = size;
            label.raycastTarget = false;
            return label;
        }

        public void Dispose()
        {
            if (_panel) Object.Destroy(_panel);
            if (_material) Object.Destroy(_material);
        }

        private void Continue()
        {
            if (Time.unscaledTime < _continueAfter || !_deck.Allows(GameCommand.Continue)) return;
            if (!_deck.Tutorial.Continue()) return;
            // Keep a second click on the same button from skipping the explanation.
            _continueAfter = Time.unscaledTime + .32f;
            if (_deck.Tutorial.Step == TutorialStep.Leaving) _exit();
            else Refresh();
        }

        public void Refresh()
        {
            var step = _deck.Tutorial.Step;
            bool drawing = step == TutorialStep.DrawFirstCard;
            _panel.SetActive(!drawing);
            _target.transform.localScale = drawing ? Vector3.one * 1.05f : Vector3.one;
            _target.interactable = drawing;
            if (drawing) return;
            var keys = step switch
            {
                TutorialStep.Welcome => ("tutorial.welcome", "tutorial.intro"),
                TutorialStep.ExplainDraw => ("tutorial.draw", "tutorial.instructions"),
                _ => ("tutorial.done", "tutorial.finish")
            };
            _title.text = GameText.Get(keys.Item1);
            _body.text = GameText.Get(keys.Item2);
        }
    }
}
