using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Events;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.Assets.Scripts.Scoring.Rules.Forests;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.Assets.Scripts.Scoring.Rules.Monsters;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.Rules.Villages;
using Kartografowie.General;
using System.Collections;
using System.Collections.Generic;
using TMPro;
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
        public TextMeshProUGUI TotalScore;

        private ScoringContext _scoringContext;
        private GridManager _gridManager;
        private CoinTracker _coinTracker;

        public SoloResult Result { get; private set; }
        public ScoringContext Context => _scoringContext;
        public int Coins => _coinTracker?.CoinsCount ?? 0;

        private void OnEnable() => Subscribe();

        private void Subscribe()
        {
            if (_scoringContext == null) return;
            SeasonEndEvent.OnSeasonEnd += OnSeasonEnd;
            _coinTracker.Subscribe();
        }

        private void OnDisable()
        {
            if (SeasonEndEvent != null) SeasonEndEvent.OnSeasonEnd -= OnSeasonEnd;
            _coinTracker?.Dispose();
        }

        private IEnumerator Start()
        {
            while (_gridManager == null)
            {
                _gridManager = FindAnyObjectByType<GridManager>();
                yield return null;
            }
            _coinTracker = new CoinTracker(ShapeDrawnEvent, OnCoinAddedEvent, _gridManager);
            InitializeScoringRules();
            if (isActiveAndEnabled) Subscribe();
            else _coinTracker.Dispose();
        }

        // A predefined deal can be supplied before Start, e.g. by a scenario.
        public IReadOnlyList<ScoringRule> InitialDeal { private get; set; }
        private readonly MonsterPenaltyRule monsters = new();

        private static ScoringRule[] Deal()
        {
            var groups = new ScoringRule[][]
            {
                new ScoringRule[] { new MountainWildsRule(), new ForestWatchRule(), new ForestTowerRule(), new GroveRule() },
                new ScoringRule[] { new MageValleyRule(), new FieldPondRule(), new WideShoreRule(), new GoldenGranaryRule() },
                new ScoringRule[] { new ColonyRule(), new FortificationsRule(), new GreatCityRule(), new FertilePlainsRule() },
                new ScoringRule[] { new HideoutsRule(), new BorderlandsRule(), new TradeRouteRule(), new LostLandsRule() }
            };
            var cards = new ScoringRule[groups.Length];
            for (int i = 0; i < groups.Length; i++)
            {
                int slot = Random.Range(0, i + 1);
                cards[i] = cards[slot];
                cards[slot] = groups[i][Random.Range(0, groups[i].Length)];
            }
            return cards;
        }

        private void InitializeScoringRules()
        {
            _scoringContext = new ScoringContext(InitialDeal ?? Deal());
            foreach (var pair in Context.Cards)
                OnScoringRuleAdded.RaiseEvent(pair.Value, pair.Key, this);
        }

        private void OnSeasonEnd(Seasons endingSeason, bool isGameOver)
        {
            if (Result != null) return;
            void Record(Edicts key, int points)
            {
                Context.SetScore(endingSeason, key, points);
                OnScoreUpdated.RaiseEvent(endingSeason, key, points);
            }

            foreach (var slot in Context.ActiveEdicts(endingSeason))
                Record(slot, Context.Cards[slot].CalculateScore(_gridManager));
            Record(Edicts.Monsters, monsters.CalculateScore(_gridManager));
            Record(Edicts.Coins, _coinTracker.CoinsCount);
            TotalScore.text = GameText.Format("game.score", Context.TotalScore);
            if (!isGameOver) return;
            Result = SoloResult.From(Context);
            TotalScore.text = GameText.Format("game.solo", Result.Rating);
            UI.SoloSummary.Show(TotalScore, Result);
        }
    }
}
