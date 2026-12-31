using System.Linq;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using TMPro;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    [System.Serializable]
    internal sealed class ExplorationView
    {
        [SerializeField] private GameObject drawPanel, choicePanel, ambushPanel, ruinsNotice;
        [SerializeField] private TextMeshProUGUI heading, historyText, cardName, cost, ambushName;
        [SerializeField] private CardOptionsView options;
        private int _drawCount = -1;
        private int _version = -1;
        private bool _resolving;
        internal RectTransform TitleArea => heading.rectTransform;
        public bool Ambush { get; private set; }
        public bool Selecting { get; private set; }
        public bool Ruins { get; private set; }

        private CanvasGroup choiceInput;

        public void SetLocked(bool locked)
        {
            if (!choiceInput) choiceInput = choicePanel.gameObject.AddComponent<CanvasGroup>();
            if (choiceInput.interactable == locked) choiceInput.interactable = !locked;
        }

        public void DismissAmbush() => Ambush = false;

        public void Refresh(DeckManager deck, ShapePreview preview, bool force = false)
        {
            bool drawn = _drawCount != deck.Drawn.Count || _version != deck.SeasonVersion;
            if (!force && !drawn && _resolving == deck.Resolving) return;
            _version = deck.SeasonVersion;
            _drawCount = deck.Drawn.Count;
            _resolving = deck.Resolving;
            var card = deck.CurrentCard;
            if (drawn) Ambush = card is AmbushCard;
            Ruins = card && card.IsRuins;
            Selecting = deck.Resolving && !Ambush;
            heading.text = GameText.Get(deck.Finished ? "game.end" : Ambush ? "game.ambush" :
                Ruins ? "game.ruins" : "game.explore");
            heading.color = DeskStyle.Tint(Ambush ? "823C32" : "37271C");
            drawPanel.SetActive(!deck.Finished && !Ambush && !Selecting);
            choicePanel.SetActive(Selecting && deck.Tutorial == null);
            ambushPanel.SetActive(Ambush);
            ruinsNotice.SetActive(Ruins);
            historyText.text = _drawCount == 0 ? "–" :
                string.Join("\n", deck.Drawn.Reverse().Take(3).Select(c => c.CardName));
            options.Clear();
            if (Ambush) ambushName.text = card.CardName;
            if (!choicePanel.activeSelf) return;
            cardName.text = card.CardName;
            cost.text = GameText.Format("game.cost", card.TimeValue);
            options.Show(deck, preview);
        }

        public void UpdateSelection() => options.UpdateSelection();
    }
}
