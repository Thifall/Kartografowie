using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards.UI;
using Kartografowie.General;
using Kartografowie.Shapes;
using Kartografowie.Terrains;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Cards
{
    public class DeckManager : MonoBehaviour
    {
        public List<DiscoveryCard> deck; // Lista wszystkich kart odkryć, punkt wyjścia sezonu
        public List<AmbushCard> ambushDeck; // List kart zasadzki
        public SeasonManager seasonManager;
        public CardDrawEventSO cardDrawEvent;
        public ShapeSelectedEventSO shapeSelectedEvent;
        public TerrainSelectedEventSO terrainSelectedEvent;
        public SeasonEndEventSO seasonEndEvent;
        public ShapeDrawnEventSO shapeDrawnEvent;
        public GameObject NormalCardPrefab;
        public GameObject RuinsCardPrefab;
        public Transform CardStackParent;
        [SerializeField]
        public GameMode GameMode;

        private List<DiscoveryCard> seasonDeck = new(); //używany do manipulacji talią podczas rozgrywki
        private readonly List<GameObject> activeCards = new();
        private bool gameOver = false;
        private DiscoveryCard currentCard;
        [SerializeField] private ShapePreview preview;
        private bool resolving;
        public bool Resolving => resolving;
        public DiscoveryCard CurrentCard => currentCard;
        public CardUI CurrentView { get; private set; }

        void Start()
        {
            if (preview == null)
            {
                Debug.LogError($"DeckManager on {name}: missing ShapePreview reference.", this);
                SetDrawButtonInteractable(false);
                return;
            }
            PrepareDeckForNewSeason();
        }

        private void OnDisable()
        {
            if (seasonEndEvent != null) seasonEndEvent.OnSeasonEnd -= OnSeasonEnd;
            if (shapeDrawnEvent != null) shapeDrawnEvent.OnShapeDrawn -= OnShapeDrawn;
        }

        private void OnEnable()
        {
            if (seasonEndEvent == null || shapeDrawnEvent == null) return;
            seasonEndEvent.OnSeasonEnd += OnSeasonEnd;
            shapeDrawnEvent.OnShapeDrawn += OnShapeDrawn;
        }

        private void OnShapeDrawn(Shape shape)
        {
            resolving = false;
            if (CurrentView != null) CurrentView.DisableChoices();
            SetDrawButtonInteractable(!gameOver);
        }

        void PrepareDeckForNewSeason()
        {
            if (gameOver)
            {
                return;
            }
            seasonDeck = PrepareSeason(deck, seasonDeck, ambushDeck, Random.Range);
            ShuffleSeasonDeck();
        }

        public static List<DiscoveryCard> PrepareSeason(IEnumerable<DiscoveryCard> regular,
            IEnumerable<DiscoveryCard> remaining, List<AmbushCard> pool, System.Func<int, int, int> choose)
        {
            var cards = new List<DiscoveryCard>(regular);
            cards.AddRange(remaining.OfType<AmbushCard>());
            if (pool.Count > 0)
            {
                int index = choose(0, pool.Count);
                cards.Add(pool[index]);
                pool.RemoveAt(index);
            }
            return cards;
        }

        private void ShuffleSeasonDeck()
        {
            if (GameMode == GameMode.Tutorial) { return; }
            seasonDeck = seasonDeck.OrderBy(c => Random.value).ToList();
        }

        private void ClearCardStack()
        {
            foreach (var card in activeCards)
            {
                Destroy(card);
            }
            activeCards.Clear();
        }

        public void DrawCard()
        {

            if (gameOver || resolving || preview == null || !preview.Ready || !preview.WasShapePlaced()) return;
            if (seasonManager.IsSeasonOver()) seasonManager.NextSeason();
            if (gameOver || seasonDeck.Count == 0) return;

            if (CurrentView != null) CurrentView.DisableChoices();
            currentCard = seasonDeck[0];
            resolving = !currentCard.IsRuins;
            SetDrawButtonInteractable(!resolving);
            seasonDeck.RemoveAt(0);
            ApplyCardEffects(currentCard);
            CreateNewCardUI();
            cardDrawEvent.RaiseEvent(currentCard);
            if (!resolving || currentCard is AmbushCard) return;

            if (preview.ForcedSquare)
            {
                CurrentView.ShowForcedSquare(preview.ForcedPrefab);
                terrainSelectedEvent.RaiseEvent(CellType.Forest);
            }
            else
            {
                shapeSelectedEvent.RaiseEvent(currentCard.availableShapes[0]);
                terrainSelectedEvent.RaiseEvent(currentCard.availableTerrains[0]);
            }
        }

        private void CreateNewCardUI()
        {
            GameObject cardUI = Instantiate(currentCard.IsRuins ? RuinsCardPrefab : NormalCardPrefab, CardStackParent);
            cardUI.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -40 * activeCards.Count);
            CurrentView = cardUI.GetComponent<CardUI>();
            CurrentView.SetupCardUI(currentCard);
            activeCards.Add(cardUI);
        }

        void ApplyCardEffects(DiscoveryCard card)
        {
            if (seasonDeck.Count < 1)
            {
                SetDrawButtonInteractable(false);
                SetDrawButtonColor(Color.gray);
                SetDrawButtonText(GameText.Get("game.empty"));
            }
            //season manager update -> should react to event
            seasonManager.ProgressSeason(card.TimeValue);
        }

        private void SetDrawButtonInteractable(bool interactable)
        {
            gameObject.GetComponent<Button>().interactable = interactable;
        }

        private void SetDrawButtonColor(Color color)
        {
            gameObject.GetComponent<Image>().color = color;
        }

        private void SetDrawButtonText(string text)
        {
            gameObject.GetComponentInChildren<TextMeshProUGUI>().text = text;
        }

        public void OnSeasonEnd(Seasons endingSeason, bool gameEnded)
        {
            ClearCardStack();
            gameOver = gameEnded;
            if (gameOver)
            {
                SetDrawButtonInteractable(false);
                SetDrawButtonColor(Color.red);
                SetDrawButtonText(GameText.Get("game.end"));
                return;
            }
            PrepareDeckForNewSeason();
        }
    }
}
