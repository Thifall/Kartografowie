using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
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
        private static readonly CellType[] FallbackTerrains =
            { CellType.Forest, CellType.Field, CellType.Village, CellType.Water, CellType.Monster };

        public IReadOnlyList<CellType> TerrainOptions => preview.ForcedSquare
            ? FallbackTerrains : currentCard.availableTerrains;
        public IReadOnlyList<GameObject> ShapeOptions => preview.ForcedSquare
            ? new[] { preview.ForcedPrefab } : currentCard.availableShapes;

        public bool SelectTerrain(CellType terrain)
        {
            if (!Allows(GameCommand.Place) || !TerrainOptions.Contains(terrain)) return false;
            terrainSelectedEvent.RaiseEvent(terrain);
            return true;
        }

        public bool SelectShape(GameObject shape)
        {
            if (!Allows(GameCommand.Place) || !shape || !ShapeOptions.Contains(shape)) return false;
            if (preview.SelectedShape != shape) shapeSelectedEvent.RaiseEvent(shape);
            return true;
        }

        private bool _ordered;
        public TutorialController Tutorial { get; private set; }
        public GameMode GameMode => Tutorial == null ? GameMode.Normal : GameMode.Tutorial;
        public TurnPhase Phase => Finished ? TurnPhase.Finished :
            resolving ? (preview.WasShapePlaced() ? TurnPhase.Resolving : TurnPhase.Placement) :
            seasonManager.Progress.AtLimit ? TurnPhase.EndSeason :
            preview.RequiresRuins ? TurnPhase.AwaitingRuinsCard : TurnPhase.Draw;

        public bool Allows(GameCommand command)
        {
            if (Tutorial != null && !Tutorial.Allows(command)) return false;
            if (command == GameCommand.Exit) return true;
            if (!preview || !preview.Ready || !isActiveAndEnabled) return false;
            return command switch
            {
                GameCommand.Draw => !Empty && (Phase == TurnPhase.Draw || Phase == TurnPhase.AwaitingRuinsCard),
                GameCommand.Place => Phase == TurnPhase.Placement,
                GameCommand.EndSeason => Phase == TurnPhase.EndSeason,
                GameCommand.Continue => Tutorial != null,
                _ => false
            };
        }

        private void Awake()
        {
            var scenario = SessionConfig.Consume();
            if (!scenario) return;
            try
            {
                Tutorial = scenario.Configure(this, FindAnyObjectByType<LayoutSetup>(), GetComponent<ScoreManager>());
            }
            catch (System.InvalidOperationException error)
            {
                Debug.LogError(error.Message, this);
                enabled = false;
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
                return;
            }
            preview.PlacementAllowed = () => Allows(GameCommand.Place);
        }

        public void UseOrderedDeck(IEnumerable<DiscoveryCard> cards)
        {
            if (_drawn.Count != 0 || seasonDeck.Count != 0) throw new System.InvalidOperationException("Deal already started.");
            deck = cards.ToList();
            ambushDeck.Clear();
            _ordered = true;
        }

        public bool EndSeason()
        {
            if (!Allows(GameCommand.EndSeason)) return false;
            seasonManager.NextSeason();
            return true;
        }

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

        private void OnShapeDrawn(ShapeOption shape)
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
            if (_ordered) { return; }
            seasonDeck = seasonDeck.OrderBy(c => Random.value).ToList();
        }

        public void DrawCard()
        {

            if (!Allows(GameCommand.Draw)) return;

            currentCard = seasonDeck[0];
            resolving = !currentCard.IsRuins;
            seasonDeck.RemoveAt(0);
            _drawn.Add(currentCard);
            seasonManager.ProgressSeason(currentCard.TimeValue);
            cardDrawEvent.RaiseEvent(currentCard);
            Tutorial?.CardDrawn(currentCard.CardId);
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
            if (gameOver || (int)endingSeason != SeasonVersion) return;
            SeasonVersion++;
            _drawn.Clear();
            currentCard = null;
            gameOver = gameEnded;
            if (!gameOver) PrepareDeckForNewSeason();
            Changed?.Invoke();
        }
    }
}
