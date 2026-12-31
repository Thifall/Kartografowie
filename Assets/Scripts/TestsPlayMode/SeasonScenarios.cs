using System.Collections;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.Assets.Scripts.Scoring.Rules.Forests;
using Kartografowie.Assets.Scripts.Scoring.Rules.PlainsAndWaters;
using Kartografowie.Assets.Scripts.Scoring.Rules.Villages;
using Kartografowie.Assets.Scripts.Scoring.Rules.Misc;
using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        private class Round
        {
            public readonly string Moves, Board;
            public readonly int[] Points;

            public Round(string moves, string board, int first, int second, int coins, int penalty)
            {
                Moves = moves;
                Board = board;
                Points = new[] { first, second, coins, penalty };
            }
        }

        // Bottom row first. The first four boards are A, the next four are B.
        private static readonly Round[] Rounds =
        {
            new Round("0,0 4,0 1,1 6,0 3,1", "PPWWWWLLM../VVVVV.LG.M./.VGV..L...M/.........../.........../.....G...../.........../.........../.L......G../...G......./...........", 2, 2, 2, -5),
            new Round("9,0 2,3 8,2 4,2 5,3", "PPWWWWLLMPP/VVVVV.LG.M./.VGVLLLVVVM/WWWWLVV.V../....LV...../.....G...../.........../.........../.L......G../...G......./...........", 2, 8, 5, -3),
            new Round("9,3 2,4 7,4 9,4", "PPWWWWLLMPP/VVVVV.LG.M./.VGVLLLVVVM/WWWWLVV.VPP/WWWWLVVVVLL/.....G.V.L./.........L./.........../.L......G../...G......./...........", 16, 12, 6, -2),
            new Round("0,5 2,6 5,6 7,6", "PPWWWWLLMPP/VVVVV.LG.M./.VGVLLLVVVM/WWWWLVV.VPP/WWWWLVVVVLL/PP...G.V.L./WWWWVVVLLL./.....V.L.../.L.....LG../...G......./...........", 12, 3, 7, -2),
            new Round("0,0 4,0 4,1 6,0 0,1", "PPWWWWLLM../VVGVVVL..M./V...V.L..GM/.....G...../.....X...../....XXX..../....XX...../.....X...../..LG......./........G../...........", 2, 2, 2, -4),
            new Round("9,0 2,3 7,3 9,3 7,1", "PPWWWWLLMPP/VVGVVVLVVM./V...V.LV.GM/WWWW.GVVVLL/.....X.V.L./....XXX..L./....XX...../.....X...../..LG......./........G../...........", 2, 8, 4, -1),
            new Round("1,2 2,4 1,5 7,5", "PPWWWWLLMPP/VVGVVVLVVM./VPP.V.LV.GM/WWWW.GVVVLL/WWWW.X.V.L./VVV.XXXLLL./.V..XX.L.../.....X.L.../..LG......./........G../...........", 8, 6, 6, -1),
            new Round("2,6 2,7 9,6 0,8", "PPWWWWLLMPP/VVGVVVLVVM./VPP.V.LV.GM/WWWW.GVVVLL/WWWW.X.V.L./VVV.XXXLLL./.VPPXX.LVVV/WWWW.X.L.V./LLLG......./L.......G../L..........", 6, 6, 7, -1)
        };

        private static readonly string[] Order =
            { "farmland", "fishing_village", "farmstead", "orchard", "city" };

        private static IEnumerator Scenario(bool variantB, bool fallback, bool assisted = false)
        {
            void Configure(Scene scene, LoadSceneMode mode)
            {
                var layout = Find<LayoutSetup>();
                layout.mapVariants = new[] { layout.mapVariants[variantB ? 1 : 0] };
                Find<ScoreManager>().InitialDeal = new ScoringRule[]
                    { new ForestWatchRule(), new FieldPondRule(), new ColonyRule(), new BorderlandsRule() };
                var deck = Find<DeckManager>();
                var cards = deck.deck.ToList();
                var goblins = deck.ambushDeck.Single(c => c.CardId == "goblin_attack");
                var ordered = Order.Select(id => cards.Single(c => c.CardId == id)).ToList();
                if (!fallback)
                    ordered.InsertRange(0, new DiscoveryCard[] { cards.First(c => c.IsRuins), goblins,
                        cards.Single(c => c.CardId == "rift") });
                deck.UseOrderedDeck(ordered);
            }
            SessionConfig.Prepare(assisted);
            SceneManager.sceneLoaded += Configure;
            try { yield return LoadGame(); }
            finally { SceneManager.sceneLoaded -= Configure; }
            if (!fallback) Find<DeckManager>().deck.RemoveRange(0, 3);
            Time.timeScale = 16;
        }

        private static IEnumerator WaitForTurn(DeckManager deck)
        {
            float deadline = Time.realtimeSinceStartup + 6f;
            while (deck.Resolving && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.IsFalse(deck.Resolving, deck.CurrentCard.CardId);
        }

        private static void Place(int x, int y)
        {
            var grid = Find<GridManager>();
            var preview = Find<ShapePreview>();
            preview.ConfirmAt(grid.GetGridOriginTraverse() + new Vector3(x, y) * grid.GetSquareSize());
            Assert.IsTrue(preview.WasShapePlaced(), $"Rejected at {x},{y}");
        }

        private static string Snapshot(GridManager grid)
        {
            return string.Join("/", Enumerable.Range(0,11).Select(y =>
                new string(Enumerable.Range(0,11).Select(x =>
                    ".LPVWGXM"[(int)grid.GetSquareByPosition(new Vector2Int(x,y)).CurrentCellType]).ToArray())));
        }

        [UnityTest]
        public IEnumerator RepeatedPrimaryActionCannotSkipRuins()
        {
            yield return Scenario(false, false);
            var desk = Find<GameplayCoordinator>();
            var deck = Find<DeckManager>();
            desk.PrimaryShortcut();
            GameObject.Find("PrimaryActionButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.AreEqual(TurnPhase.AwaitingRuinsCard, deck.Phase);
            Assert.AreEqual(1, deck.Drawn.Count);
            Assert.IsTrue(deck.CurrentCard.IsRuins);
        }

        [UnityTest]
        public IEnumerator SoloCanResolveMovesAndScoreWithoutCanvas() => PlayWithoutCanvas(false);

        [UnityTest]
        public IEnumerator MapBCanScoreWithoutCanvas() => PlayWithoutCanvas(true);

        private IEnumerator PlayWithoutCanvas(bool variantB)
        {
            yield return Scenario(variantB, true);
            foreach (var canvas in Object.FindObjectsByType<Canvas>())
                Object.Destroy(canvas.rootCanvas.gameObject);
            yield return null;
            Assert.IsNull(Object.FindAnyObjectByType<Canvas>());
            var deck = Find<DeckManager>();
            var score = Find<ScoreManager>();
            var grid = Find<GridManager>();
            var preview = Find<ShapePreview>();
            deck.DrawCard();
            Assert.AreEqual("farmland", deck.CurrentCard.CardId);
            preview.ConfirmAt(new Vector3(-999, -999));
            Assert.IsFalse(preview.WasShapePlaced());
            Place(0, 0);
            yield return WaitForTurn(deck);
            Assert.AreEqual(1, score.Coins);
            int changes = 0;
            score.Changed += () => changes++;
            foreach (Seasons season in System.Enum.GetValues(typeof(Seasons)))
            {
                Assert.AreEqual(season, deck.seasonManager.Progress.Current);
                var card = deck.CurrentCard;
                var coins = score.Coins;
                var expected = score.EvaluateSeason(season);
                var repeated = score.EvaluateSeason(season);
                Assert.AreEqual(4, repeated.Count);
                Assert.AreEqual((int)season, changes);
                Assert.AreEqual(changes * 4, score.Context.Scores.Count);
                Assert.AreEqual(coins, score.Coins);
                Assert.AreSame(card, deck.CurrentCard);
                if (season == Seasons.Spring)
                    Assert.AreEqual("farmland", expected[Edicts.Coins].Contributions.Single().SourceId);
                deck.seasonManager.ProgressSeason(8);
                Assert.IsTrue(deck.EndSeason());
                Assert.IsFalse(deck.EndSeason());
                Assert.AreEqual((int)season + 1, changes);
                Assert.AreEqual(changes * 4, score.Context.Breakdowns.Count);
                foreach (var pair in expected)
                {
                    Assert.AreEqual(pair.Value.Total, repeated[pair.Key].Total);
                    Assert.AreEqual(pair.Value.Total, score.Context.GetScore(season, pair.Key));
                }
                if (deck.Finished) break;
                deck.DrawCard();
                foreach (var cell in grid.GetAvailableEmptySquares())
                {
                    preview.SelectPosition(cell.transform.position);
                    if (preview.CanConfirm) break;
                }
                preview.ConfirmPending();
                yield return WaitForTurn(deck);
            }
            Assert.IsTrue(deck.Finished);
            Assert.AreEqual(score.Context.TotalScore - 89, score.Result.Rating);
        }

        [UnityTest]
        public IEnumerator HeaderSpinsOnceForAnEarnedCoinAndNeverForRestore()
        {
            yield return Scenario(false, true);
            Time.timeScale = 1;
            var counter = Find<CoinCounter>();
            var animator = Find<SeasonHeader>().GetComponentInChildren<Animator>();
            Find<DeckManager>().DrawCard();
            Place(0, 0);
            int starts = 0;
            bool rotating = false;
            for (int pass = 0; pass < 2; pass++)
            {
                float until = Time.time + 2.5f;
                while (Time.time < until)
                {
                    yield return null;
                    bool spin = animator.GetCurrentAnimatorStateInfo(0).IsName("GoldCoinRotation");
                    if (spin && !rotating) starts++;
                    rotating = spin;
                }
                Assert.AreEqual(1, starts);
                Assert.IsFalse(rotating);
                counter.enabled = false;
                counter.enabled = true;
            }
        }

        [UnityTest]
        public IEnumerator ReconnectingViewsDoesNotAwardAnotherCoin()
        {
            yield return Scenario(false, true);
            var view = Find<GameplayCoordinator>();
            var counter = Find<CoinCounter>();
            counter.enabled = false;
            var deck = Find<DeckManager>();
            view.enabled = false;
            deck.DrawCard();
            Place(0, 0);
            yield return WaitForTurn(deck);
            var score = Find<ScoreManager>();
            Assert.AreEqual(1, score.Coins);
            view.enabled = true;
            counter.enabled = true;
            Assert.AreEqual("1", counter.GetComponent<TMPro.TMP_Text>().text);
            yield return null;
            Assert.That(GameObject.Find("CardHistory").GetComponent<TMPro.TMP_Text>().text, Does.Contain(deck.Drawn.Last().CardName));
            Assert.AreEqual(1, score.Coins);
            Assert.NotNull(Find<SeasonHeader>().GetComponentInChildren<Animator>());
        }

        [UnityTest]
        public IEnumerator OccupiedRuinsAllowFreeSquareThenFullMapPasses()
        {
            yield return Scenario(false, false);
            var deck = Find<DeckManager>();
            var preview = Find<ShapePreview>();
            var grid = Find<GridManager>();
            foreach (var cell in grid.GetAvailableEmptySquares().ToList())
                cell.CellState.SetCellType(CellType.Field);
            grid.GetSquareByPosition(Vector2Int.zero).CellState.SetCellType(CellType.Default);
            deck.DrawCard();
            deck.DrawCard();
            yield return WaitForTurn(deck);
            Assert.IsTrue(preview.RequiresRuins);
            deck.DrawCard();
            Assert.IsTrue(preview.ForcedSquare);
            Assert.IsFalse(preview.RequiresRuins);
            Place(0,0);
            yield return WaitForTurn(deck);
            string full = Snapshot(grid);
            deck.DrawCard();
            Assert.IsFalse(deck.Resolving);
            Assert.AreEqual(full, Snapshot(grid));
        }

        [UnityTest]
        public IEnumerator ForcedTerrainAndReset()
        {
            yield return Scenario(false, true);
            var deck = Find<DeckManager>();
            var grid = Find<GridManager>();
            var preview = Find<ShapePreview>();
            foreach (var cell in grid.GetAvailableEmptySquares().ToList())
                cell.CellState.SetCellType(CellType.Field);
            grid.GetSquareByPosition(Vector2Int.zero).CellState.SetCellType(CellType.Default);
            deck.DrawCard();
            Assert.IsTrue(preview.ForcedSquare);
            var eventChannel = Find<ScoreManager>().ShapeDrawnEvent;
            bool noBonus = false;
            void Observe(Shapes.ShapeOption shape) => noBonus = shape == null || !shape.GrantsCoin;
            yield return null;
            Assert.AreEqual(5, deck.TerrainOptions.Count);
            Assert.AreEqual(1, deck.ShapeOptions.Count);
            Assert.IsFalse(deck.SelectTerrain(CellType.Mountain));
            Assert.IsFalse(deck.SelectShape(deck.CurrentCard.Options[0]));
            Assert.IsNull(GameObject.Find("BonusCoin"));
            foreach (var terrain in deck.TerrainOptions)
            {
                var button = GameObject.Find("Terrain " + terrain).GetComponent<UnityEngine.UI.Button>();
                button.onClick.Invoke();
                Assert.AreEqual(terrain, preview.SelectedTerrain);
            }
            Assert.IsTrue(deck.SelectTerrain(CellType.Water));
            eventChannel.OnShapeDrawn += Observe;
            try
            {
                Place(0,0);
                yield return WaitForTurn(deck);
                Assert.IsTrue(noBonus);
            }
            finally { eventChannel.OnShapeDrawn -= Observe; }
            Assert.AreEqual(CellType.Water, grid.GetSquareByPosition(Vector2Int.zero).CurrentCellType);
            Assert.IsFalse(preview.ForcedSquare);
            for (int x = 0; x < 4; x++)
                grid.GetSquareByPosition(new Vector2Int(x,0)).CellState.SetCellType(CellType.Default);
            deck.DrawCard();
            Assert.IsFalse(preview.ForcedSquare);
            Assert.AreEqual(2, deck.TerrainOptions.Count);
        }

        [UnityTest]
        public IEnumerator DeskConfirmsOnlySelectedMovesAndShowsSeasonScore()
        {
            yield return Scenario(false, true);
            var deck = Find<DeckManager>();
            var preview = Find<ShapePreview>();
            var grid = Find<GridManager>();
            var action = GameObject.Find("PrimaryActionButton").GetComponent<UnityEngine.UI.Button>();
            var label = action.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            Assert.AreEqual("Dobierz kartę",label.text);
            action.onClick.Invoke();
            yield return null;
            Assert.IsFalse(action.interactable);
            var before = Snapshot(grid);
            foreach (var cell in grid.GetAvailableEmptySquares())
            {
                preview.SelectPosition(cell.transform.position);
                if (preview.CanConfirm) break;
            }
            yield return null;
            Assert.AreEqual(before,Snapshot(grid));
            Assert.IsTrue(action.interactable);
            Assert.AreEqual("Zatwierdź",label.text);
            action.onClick.Invoke();
            yield return WaitForTurn(deck);
            yield return null;
            Assert.AreNotEqual(before,Snapshot(grid));
            deck.seasonManager.ProgressSeason(8-deck.seasonManager.Progress.Elapsed);
            yield return null;
            Assert.AreEqual("Zobacz punktację",label.text);
            action.onClick.Invoke();
            yield return null;
            Assert.NotNull(GameObject.Find("SeasonSummary"));
            var dialog = GameObject.Find("SeasonSummary");
            CheckLayout("SeasonSummary");
            Find<GameplayCoordinator>().PrimaryShortcut();
            Assert.IsTrue(dialog.activeSelf);
            dialog.transform.Find("Score/Map").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.IsFalse(dialog.activeSelf);
            Find<GameplayCoordinator>().PrimaryShortcut();
            Assert.IsTrue(dialog.activeSelf);
            GameObject.Find("StartSeasonButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return null;
            Assert.IsNull(GameObject.Find("SeasonSummary"));
            Assert.AreEqual(Seasons.Summer,deck.seasonManager.Progress.Current);
            Assert.AreEqual(0,deck.seasonManager.Progress.Elapsed);
        }

        [UnityTest]
        public IEnumerator EveryRuleFitsEverySlotAndRestoresItsDeal()
        {
            yield return Scenario(false, false);
            var context = Find<ScoreManager>().Context;
            var cards = Object.FindObjectsByType<EdictCard>();
            Assert.AreEqual(4, cards.Select(c => c.Slot).Distinct().Count());
            Canvas.ForceUpdateCanvases();
            foreach (var card in cards)
            {
                var title = card.transform.Find("Rule/Name").GetComponent<TMPro.TMP_Text>();
                var description = card.transform.Find("Rule/Description").GetComponent<TMPro.TMP_Text>();
                foreach (var rule in ScoreManager.RuleGroups().SelectMany(group => group))
                {
                    card.Present(rule, true);
                    title.ForceMeshUpdate();
                    description.ForceMeshUpdate();
                    Assert.AreEqual(rule.GetName(), title.text);
                    card.transform.Find("Help").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                    Assert.IsTrue(card.ExampleOpen, rule.Key);
                    CheckLayout();
                    var panel = card.transform.Find("Example");
                    Assert.Greater(panel.GetComponentInChildren<ScoreOutline>().SegmentCount, 0);
                    var points = panel.Find("Points").GetComponent<TMPro.TMP_Text>();
                    points.ForceMeshUpdate();
                    Assert.IsFalse(points.isTextOverflowing, rule.Key);
                    card.CloseExample();
                    Assert.IsFalse(title.isTextOverflowing || description.isTextOverflowing, $"{card.Slot} {rule.Key}");
                }
                card.gameObject.SetActive(false);
                card.gameObject.SetActive(true);
                Assert.AreEqual(context.Cards[card.Slot].GetName(), title.text);
            }
            Assert.IsEmpty(context.Scores);
        }

        [UnityTest]
        public IEnumerator ExampleAndCardUseOneToggle()
        {
            yield return Scenario(false, true);
            var card = Object.FindObjectsByType<EdictCard>().First(c => !c.Active);
            card.Present(new FieldPondRule(), false);
            var click = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
            for (int i = 0; i < 4; i++)
            {
                card.OnPointerClick(click);
                Assert.AreEqual(i % 2 == 0, card.ExampleOpen);
            }
            card.transform.Find("Help").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.IsTrue(card.ExampleOpen);
            card.OnPointerClick(click);
            Assert.IsFalse(card.ExampleOpen);
            Assert.IsEmpty(Find<ScoreManager>().Context.Scores);
        }

        [UnityTest]
        public IEnumerator PreviewCacheFollowsCommittedMovesAndSeasons()
        {
            yield return Scenario(false, true);
            var manager = Find<ScoreManager>();
            var deck = Find<DeckManager>();
            manager.enabled = false;
            manager.enabled = true;
            var before = manager.Preview(Seasons.Spring);
            int revision = manager.BoardRevision;
            deck.DrawCard();
            Assert.AreSame(before, manager.Preview(Seasons.Spring));
            Place(0, 0);
            yield return WaitForTurn(deck);
            Assert.AreEqual(revision + 1, manager.BoardRevision);
            Assert.AreNotSame(before, manager.Preview(Seasons.Spring));
            foreach (Seasons season in System.Enum.GetValues(typeof(Seasons)))
            {
                var current = manager.Preview(season);
                Assert.AreSame(current, manager.Preview(season));
                Assert.AreEqual(4, current.Count);
                foreach (var key in manager.Context.ActiveEdicts(season))
                    Assert.IsTrue(current.ContainsKey(key));
                Assert.AreEqual(manager.Coins, current[Edicts.Coins].Total);
            }
            Assert.IsEmpty(manager.Context.Scores);
        }

        [UnityTest]
        public IEnumerator OverlayFollowsMapWithoutMovingCamera()
        {
            yield return Scenario(false, true);
            var square = new GameObject("TestSquare", typeof(RectTransform)).GetComponent<RectTransform>();
            square.SetParent(Find<GameplayCoordinator>().transform, false);
            var theme = ScriptableObject.CreateInstance<DeskStyle>();
            var overlay = new BoardScoreOverlay(square, theme);
            var cameraPosition = Camera.main.transform.position;
            var cell = new ScoreContribution("test", 1, ScoreGeometry.Cell, new[] { Vector2Int.zero });
            overlay.Show(new ScoreBreakdown("test", new[] { cell }), false);
            var lines = square.parent.Find("BoardScore").GetComponent<ScoreOutline>();
            Assert.AreEqual(4, lines.SegmentCount);
            square.sizeDelta = new Vector2(640, 640);
            overlay.Tick();
            Assert.AreEqual(square.rect.size, lines.rectTransform.rect.size);
            Assert.AreEqual(cameraPosition, Camera.main.transform.position);
            overlay.Show(new ScoreBreakdown("test", System.Array.Empty<ScoreContribution>()), false);
            Assert.Zero(lines.SegmentCount);
            overlay.Clear();
            Object.Destroy(theme);
        }

        [UnityTest]
        public IEnumerator PinnedScorePreventsDrawingUntilReleased()
        {
            yield return Scenario(false, true);
            var desk = Find<GameplayCoordinator>();
            var deck = Find<DeckManager>();
            var card = Object.FindObjectsByType<EdictCard>().First(c => c.Active);
            var click = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);
            card.OnPointerEnter(click);
            card.OnPointerExit(click);
            card.OnPointerClick(click);
            Assert.IsTrue(desk.ScorePinned);
            desk.PrimaryShortcut();
            Assert.IsNull(deck.CurrentCard);
            card.OnPointerClick(click);
            Assert.IsFalse(desk.ScorePinned);
            yield return null;
            desk.PrimaryShortcut();
            Assert.NotNull(deck.CurrentCard);
        }

        [UnityTest]
        public IEnumerator HeaderSwitchesPreviewWithoutAwardingCoins()
        {
            yield return Scenario(false, true);
            var manager = Find<ScoreManager>();
            var desk = Find<GameplayCoordinator>();
            var count = manager.Coins;
            var monsters = GameObject.Find("InspectMonsters").GetComponent<UnityEngine.UI.Button>();
            monsters.onClick.Invoke();
            yield return null;
            var penalty = GameObject.Find("Penalty").GetComponent<TMPro.TMP_Text>();
            Assert.IsNotEmpty(penalty.text);
            var coins = GameObject.Find("InspectCoins").GetComponent<UnityEngine.UI.Button>();
            coins.onClick.Invoke();
            yield return null;
            Assert.IsTrue(desk.ScorePinned);
            Assert.IsEmpty(penalty.text);
            coins.onClick.Invoke();
            Assert.IsFalse(desk.ScorePinned);
            Assert.AreEqual(count, manager.Coins);
        }

        [UnityTest]
        public IEnumerator ForecastMatchesCommittedMoveWithoutMutatingTheSession()
        {
            yield return Scenario(false, true);
            var deck = Find<DeckManager>();
            var preview = Find<ShapePreview>();
            var scores = Find<ScoreManager>();
            var grid = Find<GridManager>();
            var forecast = new MoveForecast(scores);
            deck.DrawCard();
            var board = Snapshot(grid);
            var card = deck.CurrentCard;
            var before = scores.Preview(Seasons.Spring).Values.Sum(s => s.Total);
            preview.SelectPosition(grid.GetGridOriginTraverse());
            var predicted = forecast.Read(preview, Seasons.Spring);
            Assert.IsTrue(predicted.HasValue);
            var view = Find<Kartografowie.Shapes.ShapeView>();
            new GameObject("Decoration").transform.SetParent(view.transform);
            var cells = new System.Collections.Generic.List<Vector2Int>();
            Assert.IsTrue(preview.TryFootprint(cells, out var rewarded));
            var expected = cells.ToArray();
            for (int i = 0; i < 3; i++)
            {
                yield return null;
                view.transform.position += Vector3.right * (i + 1);
                view.transform.localScale = Vector3.one * (i + 2);
                view.transform.rotation = Quaternion.Euler(0, 0, 45);
                Assert.IsTrue(preview.TryFootprint(cells, out var bonus));
                Assert.AreEqual(rewarded, bonus);
                CollectionAssert.AreEqual(expected, cells);
                Assert.AreEqual(predicted, new MoveForecast(scores).Read(preview, Seasons.Spring));
            }
            preview.CancelSelection();
            var invalid = grid.GetGridOriginTraverse() + Vector3.right * 100;
            preview.Hover(invalid);
            view.transform.position = grid.GetGridOriginTraverse();
            Assert.IsFalse(preview.LegalPreview);
            Assert.IsNull(forecast.Read(preview, Seasons.Spring));
            preview.ConfirmAt(invalid);
            Assert.AreEqual(board, Snapshot(grid));
            preview.SelectPosition(grid.GetGridOriginTraverse());
            view.transform.position = invalid;
            Assert.AreEqual(predicted, forecast.Read(preview, Seasons.Spring));
            Assert.AreEqual(board, Snapshot(grid));
            Assert.AreSame(card, deck.CurrentCard);
            Assert.IsEmpty(scores.Context.Scores);
            Assert.Zero(scores.Coins);
            preview.ConfirmPending();
            yield return WaitForTurn(deck);
            Assert.AreEqual(predicted, scores.Preview(Seasons.Spring).Values.Sum(s => s.Total) - before);
            Assert.IsNull(forecast.Read(preview, Seasons.Spring));
        }

        [UnityTest]
        public IEnumerator FourSeasonsBothMapsTwice()
        {
            foreach (bool assisted in new[] { false, true })
            foreach (bool variantB in new[] { false, true })
            {
                yield return SceneManager.LoadSceneAsync("MainMenu");
                yield return Scenario(variantB, false, assisted);
                Assert.AreEqual(assisted, SessionConfig.Assisted);
                var deck = Find<DeckManager>();
                var score = Find<ScoreManager>();
                foreach (var panel in Object.FindObjectsByType<EdictCard>())
                {
                    Assert.AreEqual(score.Context.Cards[panel.Slot].GetName(), panel.transform.Find("Rule/Name").GetComponent<TMPro.TMP_Text>().text);
                    Assert.AreEqual(System.Text.RegularExpressions.Regex.Replace(score.Context.Cards[panel.Slot].GetDescription(), @"\s+", " "),
                        panel.transform.Find("Rule/Description").GetComponent<TMPro.TMP_Text>().text);
                }
                var grid = Find<GridManager>();
                var board = ScoringBoard.Capture(grid);
                Assert.AreEqual(121, board.Positions.Count());
                Assert.AreEqual(2, board.Neighbors(board.Min).Count());
                Assert.AreEqual(3, board.Neighbors(board.Min + Vector2Int.up).Count());
                Assert.AreEqual(4, board.Neighbors(board.Min + Vector2Int.one).Count());
                var preview = Find<ShapePreview>();
                Assert.IsFalse(score.TrySeason(Seasons.Spring, out _));
                Assert.IsEmpty(score.Context.Breakdowns);
                Assert.AreEqual(0, score.Context.TotalScore);
                Assert.IsNull(score.Result);
                Assert.IsNull(GameObject.Find("SoloSummary"));
                deck.DrawCard();
                Assert.IsTrue(preview.RequiresRuins);
                Assert.AreEqual(TurnPhase.AwaitingRuinsCard, deck.Phase);
                deck.DrawCard();
                yield return WaitForTurn(deck);
                Assert.IsTrue(preview.RequiresRuins);
                Assert.AreEqual(TurnPhase.AwaitingRuinsCard, deck.Phase);
                deck.DrawCard();
                Place(variantB ? 2 : 1, 8);
                yield return WaitForTurn(deck);
                Assert.IsFalse(preview.RequiresRuins);
                deck.DrawCard();
                int total = 0;
                for (int i = 0; i < 4; i++)
                {
                    var expected = Rounds[(variantB ? 4 : 0) + i];
                    var active = Object.FindObjectsByType<EdictCard>().Where(c => c.Active).Select(c => c.Slot);
                    CollectionAssert.AreEquivalent(new[] { (Edicts)i, (Edicts)((i + 1) % 4) }, active);
                    int turn = 0;
                    foreach (var move in expected.Moves.Split(' '))
                    {
                        if (turn > 0) deck.DrawCard();
                        Assert.AreEqual(Order[turn], deck.CurrentCard.CardId);
                        if (turn == 1) Assert.IsTrue(deck.SelectTerrain(CellType.Water));
                        var xy = move.Split(',').Select(int.Parse).ToArray();
                        Place(xy[0], xy[1]);
                        deck.DrawCard();
                        Assert.AreEqual((Seasons)i, deck.seasonManager.Progress.Current);
                        yield return WaitForTurn(deck);
                        turn++;
                    }
                    Assert.AreEqual(expected.Board, Snapshot(grid), $"Variant B={variantB}, season {i}");
                    var header = Find<SeasonHeader>();
                    int limit = new[] { 8, 8, 7, 6 }[i];
                    deck.seasonManager.ProgressSeason(2);
                    Assert.That(header.Caption, Does.EndWith($"{deck.seasonManager.Progress.Elapsed}/{limit}"));
                    Assert.AreEqual(1f, header.Fraction);
                    Assert.IsTrue(deck.EndSeason());
                    Assert.IsFalse(deck.EndSeason());
                    if (!deck.Finished) deck.DrawCard();
                    var keys = new[] { (Edicts)i, (Edicts)((i+1)%4), Edicts.Coins, Edicts.Monsters };
                    for (int j = 0; j < keys.Length; j++)
                    {
                        int points = expected.Points[j];
                        var details = score.Context.Breakdowns[((Seasons)i, keys[j])];
                        Assert.AreEqual(points, details.Contributions.Sum(c => c.Points));
                        Assert.IsTrue(details.Contributions.All(c => c.RuleKey == details.RuleKey));
                        Assert.AreEqual(points, score.Context.GetScore((Seasons)i, keys[j]), $"{i} {keys[j]}");
                    }
                    total += expected.Points.Sum();
                    var coordinator = Find<GameplayCoordinator>();
                    var previousCard = deck.CurrentCard;
                    coordinator.OpenHistory((Seasons)i, keys[0]);
                    Assert.IsTrue(coordinator.ReviewingSeason);
                    coordinator.PrimaryShortcut();
                    Assert.AreSame(previousCard, deck.CurrentCard);
                    for (int source = 0; source < 4; source++)
                        GameObject.Find("Source" + source).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                    coordinator.CloseHistory();
                    Assert.IsFalse(coordinator.ReviewingSeason);
                    Assert.IsTrue(score.TrySeason((Seasons)i, out var saved));
                    Assert.AreEqual(121, saved.Board.Positions.Count());
                    Assert.IsNotEmpty(saved.Variant);
                    Assert.AreEqual(expected.Points.Sum(), saved.Total);
                    CollectionAssert.AreEquivalent(keys, saved.Scores.Keys);
                    Assert.IsTrue(score.TrySeason(Seasons.Spring, out var spring));
                    Assert.IsTrue(spring.Scores.ContainsKey(Edicts.Edict_A));
                    Assert.IsTrue(spring.Scores.ContainsKey(Edicts.Edict_B));
                    Assert.AreEqual(total, score.Context.TotalScore);
                    var bar = Find<ScoreBar>();
                    Assert.AreEqual(GameText.Format("game.total", total), bar.Caption(4));
                    Assert.AreEqual(GameText.Season(i) + "     " + expected.Points.Sum(), bar.Caption(i));
                }
                Assert.IsTrue(deck.seasonManager.Progress.Finished);
                Assert.AreEqual(variantB ? 52 : 65, total);
                Assert.AreEqual(variantB ? "Bez tytułu" : "Poplamiony Ochlapus", score.Result.Title);
                Assert.AreEqual(89, score.Result.Deduction);
                Assert.AreEqual(total - 89, score.Result.Rating);
                Assert.AreEqual(total, score.Result.Total);
                var summary = GameObject.Find("SoloSummary");
                Assert.NotNull(summary);
                CheckLayout("SoloSummary");
                var label = summary.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                Assert.That(label.text, Does.Contain(score.Result.Title));
                Assert.That(label.text, Does.Contain("25 + 24 + 16 + 24"));
                if (!variantB) Assert.That(label.text, Does.Contain("1 + 12 + 32 + 20 = 65"));
                else Assert.That(label.text, Does.Contain("Bez tytułu"));
                Assert.That(label.text, Does.Contain($"Wynik solo: {total - 89}"));
                Find<GameplayCoordinator>().PrimaryShortcut();
                Assert.IsTrue(summary.activeSelf);
                summary.transform.Find("Score/ReviewMap").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                yield return null;
                Assert.IsNull(GameObject.Find("SoloSummary"));
                Find<GameplayCoordinator>().PrimaryShortcut();
                Assert.IsTrue(summary.activeSelf);
                deck.DrawCard();
                deck.DrawCard();
                Assert.AreEqual(total, score.Context.TotalScore);
                var exit = variantB ? "Menu" : "NewGame";
                summary.transform.Find("Score/" + exit).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                if (!variantB)
                {
                    Assert.IsTrue(ModePicker.Open);
                    GameObject.Find("CancelMode").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                    Assert.AreEqual(total, score.Context.TotalScore);
                    summary.transform.Find("Score/NewGame").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                    GameObject.Find("StartMode").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                }
                yield return null;
                yield return null;
                Assert.AreEqual(variantB ? "MainMenu" : "Gameplay", SceneManager.GetActiveScene().name);
            }
        }
    }
}
