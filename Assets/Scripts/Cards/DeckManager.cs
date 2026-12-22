using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.General;
using Kartografowie.Shapes;
using Kartografowie.Terrains;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kartografowie.Cards
{
    public class DeckManager : MonoBehaviour
    {
        public List<DiscoveryCard> deck;
        public List<AmbushCard> ambushDeck;
        public SeasonManager seasonManager;
        public CardDrawEventSO cardDrawEvent;
        public ShapeSelectedEventSO shapeSelectedEvent;
        public TerrainSelectedEventSO terrainSelectedEvent;
        public SeasonEndEventSO seasonEndEvent;
        public ShapeDrawnEventSO shapeDrawnEvent;
        [SerializeField]
        public GameMode GameMode;

        private List<DiscoveryCard> seasonDeck = new();
        private readonly List<DiscoveryCard> _drawn = new();
        public IReadOnlyList<DiscoveryCard> Drawn => _drawn;
        public event System.Action Changed;
        public bool Finished => gameOver;
        public int SeasonVersion { get; private set; }
        public bool Empty => seasonDeck.Count == 0;
        public GameObject ForcedChoice => preview.ForcedSquare ? preview.ForcedPrefab : null;
        private bool gameOver = false;
        private DiscoveryCard currentCard;
        [SerializeField] private ShapePreview preview;
        private bool resolving;
        public bool Resolving => resolving;
        public DiscoveryCard CurrentCard => currentCard;

        void Start()
        {
            if (preview == null)
            {
                Debug.LogError($"DeckManager on {name}: missing ShapePreview reference.", this);
                enabled = false;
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
            Changed?.Invoke();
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

        public void DrawCard()
        {

            if (gameOver || resolving || preview == null || !preview.Ready || !preview.WasShapePlaced()) return;
            if (seasonManager.IsSeasonOver()) seasonManager.NextSeason();
            if (gameOver || seasonDeck.Count == 0) return;

            currentCard = seasonDeck[0];
            resolving = !currentCard.IsRuins;
            seasonDeck.RemoveAt(0);
            _drawn.Add(currentCard);
            seasonManager.ProgressSeason(currentCard.TimeValue);
            cardDrawEvent.RaiseEvent(currentCard);
            Changed?.Invoke();
            if (!resolving || currentCard is AmbushCard) return;

            if (preview.ForcedSquare)
            {
                terrainSelectedEvent.RaiseEvent(CellType.Forest);
            }
            else
            {
                shapeSelectedEvent.RaiseEvent(currentCard.availableShapes[0]);
                terrainSelectedEvent.RaiseEvent(currentCard.availableTerrains[0]);
            }
        }

        public void OnSeasonEnd(Seasons endingSeason, bool gameEnded)
        {
            SeasonVersion++;
            _drawn.Clear();
            currentCard = null;
            gameOver = gameEnded;
            if (!gameOver) PrepareDeckForNewSeason();
            Changed?.Invoke();
        }
    }
}
