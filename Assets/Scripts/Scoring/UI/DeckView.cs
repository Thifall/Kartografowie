using Kartografowie.Cards;
using Kartografowie.Cards.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class DeckView : MonoBehaviour
    {
        public GameObject NormalCardPrefab;
        public GameObject RuinsCardPrefab;
        public Transform CardStackParent;

        private readonly List<CardUI> _cards = new();
        [SerializeField] private DeckManager _deck;
        public CardUI CurrentView => _cards.Count == 0 ? null : _cards[_cards.Count - 1];

        private int _version;

        private void OnEnable()
        {
            _deck.Changed += Refresh;
            if (_deck.Drawn.Count != 0 || _deck.Finished || _version != _deck.SeasonVersion) Refresh();
        }

        private void OnDisable() => _deck.Changed -= Refresh;

        private void Refresh()
        {
            if (_version != _deck.SeasonVersion)
            {
                foreach (var card in _cards) Destroy(card.gameObject);
                _cards.Clear();
                _version = _deck.SeasonVersion;
            }

            while (_cards.Count < _deck.Drawn.Count)
            {
                if (CurrentView) CurrentView.DisableChoices();
                var card = _deck.Drawn[_cards.Count];
                var instance = Instantiate(card.IsRuins ? RuinsCardPrefab : NormalCardPrefab, CardStackParent);
                instance.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -40 * _cards.Count);
                var view = instance.GetComponent<CardUI>();
                view.SetupCardUI(card);
                _cards.Add(view);
            }

            if (CurrentView && !_deck.Resolving) CurrentView.DisableChoices();
            else if (CurrentView && _deck.ForcedChoice) CurrentView.ShowForcedSquare(_deck.ForcedChoice);

            GetComponent<Button>().interactable = !_deck.Finished && !_deck.Resolving && !_deck.Empty;
            if (_deck.Finished || _deck.Empty)
            {
                GetComponent<Image>().color = _deck.Finished ? Color.red : Color.gray;
                GetComponentInChildren<TextMeshProUGUI>().text = GameText.Get(_deck.Finished ? "game.end" : "game.empty");
            }
        }
    }
}
