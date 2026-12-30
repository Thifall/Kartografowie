using Kartografowie.Cards;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class TutorialOverlay : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title, _body, _caption;
        [SerializeField] private Button _next;
        private DeckManager _deck;
        private Button _target;
        private System.Action _exit;
        private float _continueAfter;

        public void Bind(DeckManager deck, Button target, System.Action exit)
        {
            _deck = deck;
            _target = target;
            _exit = exit;
            _caption.text = GameText.Get("actions.continue");
            _next.onClick.AddListener(Continue);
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
            gameObject.SetActive(!drawing);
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
