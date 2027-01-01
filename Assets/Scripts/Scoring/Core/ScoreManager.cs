using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Events;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.Assets.Scripts.Scoring.Rules.Forests;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.Assets.Scripts.Scoring.Rules.Monsters;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.Rules.Villages;
using Kartografowie.General;
using Kartografowie.Cards;
using Kartografowie.Assets.Scripts.Scoring.Rules.Coins;
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.Core
{
    public class ScoreManager : MonoBehaviour
    {
        public SeasonEndEventSO SeasonEndEvent;
        public OnScoringRuleAddedEventSO OnScoringRuleAdded;
        public OnScoreUpdatedEventSO OnScoreUpdated;
        public ShapeDrawnEventSO ShapeDrawnEvent;
        public OnCoinAddedEventSO OnCoinAddedEvent;
        public event System.Action Changed;

        private readonly Dictionary<Seasons, SeasonSnapshot> history = new();
        private string variant;
        public bool TrySeason(Seasons season, out SeasonSnapshot snapshot) =>
            history.TryGetValue(season, out snapshot);

        private ScoringContext _scoringContext;
        private GridManager _gridManager;
        private CoinTracker _coinTracker;
        private CoinsScoringRule coins;
        private Seasons cachedSeason;
        internal ScoringBoard PreviewBoard { get; private set; }
        private IReadOnlyDictionary<Edicts, ScoreBreakdown> cached;
        public int BoardRevision { get; private set; }

        internal void RestoreHistory(SessionData data)
        {
            for (int i = 0; i < data.history.Length; i++)
            {
                var season = (Seasons)i;
                var entry = data.history[i];
                var board = new ScoringBoard(Vector2Int.zero, 11, 11, point => new ScoringCell(
                    System.Enum.Parse<CellType>(entry.board[point.y * 11 + point.x]),
                    _gridManager.GetSquareByPosition(point).HasRuins));
                var scores = EvaluateSeason(season, board, entry.coinCount);
                history.Add(season, new SeasonSnapshot(season, variant, board, scores));
                foreach (var pair in scores) Context.Record(season, pair.Key, pair.Value);
            }
            if (data.Finished) Result = SoloResult.From(Context);
        }

        internal void CaptureScores(SessionData data)
        {
            data.edicts = Enumerable.Range(0, 4).Select(i => Context.Cards[(Edicts)i].Key).ToArray();
            data.score = Result?.Rating ?? Context.TotalScore;
            data.history = history.OrderBy(pair => pair.Key).Select(pair => new SessionData.SeasonData
            {
                board = TerrainIds(pair.Value.Board),
                total = pair.Value.Total,
                coinCount = pair.Value.Scores[Edicts.Coins].Total
            }).ToArray();
        }

        internal void RestoreBoard(SessionData data)
        {
            for (int i = 0; i < data.board.Length; i++)
            {
                var cell = _gridManager.GetSquareByPosition(new Vector2Int(i % 11, i / 11));
                cell.RestoreTerrain(System.Enum.Parse<CellType>(data.board[i]));
            }
            _coinTracker.Restore(data.awards);
            cached = null;
        }

        internal void CaptureBoard(SessionData data)
        {
            data.board = TerrainIds(ScoringBoard.Capture(_gridManager));
            data.awards = _coinTracker.Awards.Select(award => new SessionData.CoinData
            {
                card = award.SourceId ?? string.Empty,
                mountain = award.Cells.Count == 0 ? -1 : award.Cells[0].y * 11 + award.Cells[0].x
            }).ToArray();
        }

        private static string[] TerrainIds(ScoringBoard board) =>
            board.Positions.Select(p => board[p].Terrain.ToString()).ToArray();

        private void Invalidate(Kartografowie.Shapes.ShapeOption _)
        {
            cached = null;
            BoardRevision++;
        }

        public IReadOnlyDictionary<Edicts, ScoreBreakdown> Preview(Seasons season)
        {
            if (cached == null || season != cachedSeason)
            {
                PreviewBoard = ScoringBoard.Capture(_gridManager);
                cached = EvaluateSeason(season, PreviewBoard);
                cachedSeason = season;
            }
            return cached;
        }


        public SoloResult Result { get; private set; }
        public ScoringContext Context => _scoringContext;
        public int Coins => _coinTracker?.CoinsCount ?? 0;

        private void OnEnable() => Subscribe();

        private void Subscribe()
        {
            if (_scoringContext == null) return;
            SeasonEndEvent.OnSeasonEnd += OnSeasonEnd;
            _coinTracker.Subscribe();
            ShapeDrawnEvent.OnShapeDrawn -= Invalidate;
            ShapeDrawnEvent.OnShapeDrawn += Invalidate;
        }

        private void OnDisable()
        {
            if (SeasonEndEvent != null) SeasonEndEvent.OnSeasonEnd -= OnSeasonEnd;
            if (ShapeDrawnEvent != null) ShapeDrawnEvent.OnShapeDrawn -= Invalidate;
            cached = null;
            _coinTracker?.Dispose();
        }

        private IEnumerator Start()
        {
            while (_gridManager == null)
            {
                _gridManager = FindAnyObjectByType<GridManager>();
                yield return null;
            }
            variant = FindAnyObjectByType<LayoutSetup>()?.Variant;
            var deck = FindAnyObjectByType<DeckManager>();
            _coinTracker = new CoinTracker(ShapeDrawnEvent, OnCoinAddedEvent, _gridManager,
                () => deck != null ? deck.CurrentCard?.CardId : null);
            coins = new CoinsScoringRule(_coinTracker);
            var saved = SessionConfig.Restore;
            if (saved != null)
            {
                while (!deck.CanRestore || !_gridManager.TryGetCell(Vector2Int.zero, out _)) yield return null;
                var catalog = deck.Catalog();
                InitialDeal = saved.edicts.Select(key => catalog.Rules[key]).ToArray();
                RestoreBoard(saved);
                deck.RestoreTurn(saved, catalog);
            }
            InitializeScoringRules();
            if (saved != null) RestoreHistory(saved);
            if (isActiveAndEnabled) Subscribe();
            else _coinTracker.Dispose();
        }

        // A predefined deal can be supplied before Start, e.g. by a scenario.
        public IReadOnlyList<ScoringRule> InitialDeal { private get; set; }
        private readonly MonsterPenaltyRule monsters = new();

        public static ScoringRule[][] RuleGroups() => new ScoringRule[][]
            {
                new ScoringRule[] { new MountainWildsRule(), new ForestWatchRule(), new ForestTowerRule(), new GroveRule() },
                new ScoringRule[] { new MageValleyRule(), new FieldPondRule(), new WideShoreRule(), new GoldenGranaryRule() },
                new ScoringRule[] { new ColonyRule(), new FortificationsRule(), new GreatCityRule(), new FertilePlainsRule() },
                new ScoringRule[] { new HideoutsRule(), new BorderlandsRule(), new TradeRouteRule(), new LostLandsRule() }
            };

        private static ScoringRule[] Deal()
        {
            var groups = RuleGroups();
            var cards = new ScoringRule[groups.Length];
            for (int i = 0; i < groups.Length; i++)
            {
                int slot = SessionConfig.Rolls.Edicts.Range(0, i + 1);
                cards[i] = cards[slot];
                cards[slot] = groups[i][SessionConfig.Rolls.Edicts.Range(0, groups[i].Length)];
            }
            return cards;
        }

        private void InitializeScoringRules()
        {
            _scoringContext = new ScoringContext(InitialDeal ?? Deal());
            foreach (var pair in Context.Cards)
                OnScoringRuleAdded.RaiseEvent(pair.Value, pair.Key, this);
        }

        public IReadOnlyDictionary<Edicts, ScoreBreakdown> EvaluateSeason(Seasons season) =>
            EvaluateSeason(season, ScoringBoard.Capture(_gridManager));

        private IReadOnlyDictionary<Edicts, ScoreBreakdown> EvaluateSeason(Seasons season, ScoringBoard board, int? coinCount = null)
        {
            var results = new Dictionary<Edicts, ScoreBreakdown>(4);
            foreach (var slot in Context.ActiveEdicts(season))
                results.Add(slot, Context.Cards[slot].Evaluate(board));
            results.Add(Edicts.Monsters, monsters.Evaluate(board));
            results.Add(Edicts.Coins, coinCount.HasValue
                ? new ScoreBreakdown(CoinsScoringRule.RuleKey, _coinTracker.Awards.Take(coinCount.Value))
                : coins.Evaluate(board));
            return new System.Collections.ObjectModel.ReadOnlyDictionary<Edicts, ScoreBreakdown>(results);
        }

        // Caller has already applied the live placement rules, including forced squares and ruins.
        internal int Simulate(Seasons season, List<Vector2Int> cells, CellType terrain, bool bonus)
        {
            var before = Preview(season);
            var original = ScoringBoard.Capture(_gridManager);
            var after = new ScoringBoard(original.Min, original.Width, original.Height, p =>
                cells.Contains(p) ? new ScoringCell(terrain, original[p].HasRuins) : original[p]);
            int change = bonus ? 1 : 0;
            foreach (var p in after.Positions)
            {
                if (after[p].Terrain != CellType.Mountain || _coinTracker.HasPaid(p)) continue;
                if (after.Neighbors(p).All(n => after[n].Occupied)) change++;
            }
            foreach (var slot in Context.ActiveEdicts(season))
                change += Context.Cards[slot].Evaluate(after).Total - before[slot].Total;
            return change + monsters.Evaluate(after).Total - before[Edicts.Monsters].Total;
        }

        private void OnSeasonEnd(Seasons endingSeason, bool isGameOver)
        {
            if (Result != null || Context.Scores.ContainsKey((endingSeason, Edicts.Coins))) return;
            var board = ScoringBoard.Capture(_gridManager);
            var results = EvaluateSeason(endingSeason, board);
            history.Add(endingSeason, new SeasonSnapshot(endingSeason, variant, board, results));
            // Commit the entire season before callbacks can query or try to close it again.
            foreach (var pair in results)
                Context.Record(endingSeason, pair.Key, pair.Value);
            foreach (var pair in results)
                OnScoreUpdated.RaiseEvent(endingSeason, pair.Key, pair.Value.Total);
            if (isGameOver) Result = SoloResult.From(Context);
            Changed?.Invoke();
        }
    }
}
