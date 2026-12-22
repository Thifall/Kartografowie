using Kartografowie.Cards;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    internal sealed class TutorialOverlay
    {
        private readonly DeckManager _deck;
        private readonly GameObject _panel;
        private readonly TMP_Text _title;
        private readonly TMP_Text _body;
        private readonly Button _target;
        private readonly System.Action _exit;
        private float _continueAfter;

        public TutorialOverlay(DeckManager deck, GameObject panel, TMP_Text title, TMP_Text body,
            Button next, Button target, System.Action exit)
        {
            _deck = deck;
            _panel = panel;
            _title = title;
            _body = body;
            _target = target;
            _exit = exit;
            next.onClick.AddListener(Continue);
            Refresh();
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
