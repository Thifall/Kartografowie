using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    [System.Serializable]
    internal sealed class TurnActionsView
    {
        [SerializeField] private Button action, stack, rotate, flip;
        [SerializeField] private TextMeshProUGUI actionText, hint;
        public Button Primary => action;

        public void SetLocked(bool locked)
        {
            if (rotate.interactable == locked) rotate.interactable = !locked;
            if (flip.interactable == locked) flip.interactable = !locked;
            if (locked) action.interactable = stack.interactable = false;
        }

        public void Bind(ShapePreview preview, UnityEngine.Events.UnityAction primary)
        {
            action.onClick.AddListener(primary);
            stack.onClick.AddListener(primary);
            rotate.onClick.AddListener(preview.RotateShape);
            flip.onClick.AddListener(preview.FlipShape);
        }

        public void Refresh(DeckManager deck, ShapePreview preview, ExplorationView view, bool reviewing)
        {
            if (deck.Tutorial != null)
            {
                action.interactable = stack.interactable = deck.Allows(GameCommand.Draw);
                actionText.text = GameText.Get("tutorial.next");
                hint.text = "";
                return;
            }
            bool limit = deck.seasonManager.Progress.AtLimit;
            hint.text = preview.RequiresRuins ? GameText.Get("game.cover") : view.Selecting ?
                GameText.Get(preview.ForcedSquare ? "game.forced" : "game.click") :
                limit ? GameText.Get("game.limit") : "";
            action.interactable = stack.interactable = !deck.Resolving || (view.Selecting && preview.CanConfirm);
            actionText.text = GameText.Get(reviewing ? "actions.return_to_summary" :
                deck.Finished ? "actions.new_game" : view.Ambush ? "actions.continue" :
                view.Selecting ? "actions.confirm" : limit ? "actions.show_score" :
                view.Ruins ? "actions.draw_next" : "actions.draw_card");
        }
    }
}
