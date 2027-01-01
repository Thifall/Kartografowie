using System.Collections;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Cards;
using Kartografowie.General;
using Kartografowie.Shapes;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class GameplayCoordinator : MonoBehaviour
    {
        [SerializeField] SeasonHeader header;
        [SerializeField] CoinCounter counter;
        [SerializeField] ScoreBar scoreBar;
        [SerializeField] ExplorationView exploration;
        [SerializeField] TurnActionsView actions;
        [SerializeField] DeckManager deck;
        [SerializeField] ScoreManager scores;
        [SerializeField] ShapePreview preview;
        BoardAppearance board;
        public MapViewport Viewport { get; private set; }
        public MapInput BoardInput { get; private set; }

        private SeasonReview history;
        public bool ReviewingSeason => history != null && history.Open;

        public void OpenHistory(Seasons season, Edicts key)
        {
            if (leaving || ModePicker.Open || !scores.TrySeason(season, out var saved) ||
                !saved.Scores.ContainsKey(key)) return;
            if (ExampleOpen) source.CloseExample();
            history.Show(saved, key);
        }

        public void CloseHistory()
        {
            if (ReviewingSeason) history.Hide();
        }

        private ScoreInspector inspector;
        private MoveForecast forecast;
        private TextMeshProUGUI estimate, subtotal;
        private int? lastDelta;
        private object lastScores;

        private void UpdateAssistance()
        {
            if (forecast == null) return;
            bool available = !reviewing && !DialogOpen && !Progress.Finished;
            var current = available ? scores.Preview(Progress.Current) : null;
            if (lastScores != current)
            {
                lastScores = current;
                int? total = current?.Values.Sum(s => s.Total);
                subtotal.text = total.HasValue ? GameText.Format("game.total", total.Value) : "";
            }
            int? delta = available && !ExampleOpen && deck.Tutorial == null && deck.Allows(GameCommand.Place)
                ? forecast.Read(preview, Progress.Current) : null;
            if (lastDelta == delta) return;
            estimate.text = delta.HasValue ? GameText.Format("game.points", delta.Value.ToString("+0;-0;0")) : "";
            lastDelta = delta;
        }
        public bool ScorePinned => inspector != null && inspector.Pinned;
        EdictCard source;
        bool ExampleOpen => source && source.ExampleOpen;

        void RequestExample(EdictCard card)
        {
            if (DialogOpen || leaving || reviewing) return;
            if (source && source != card) source.CloseExample();
            source = card;
            source.ToggleExample();
        }

        void OnDestroy()
        {
            foreach (var card in edicts) if (card) card.Requested -= RequestExample;
            if (scores) scores.Changed -= ShowResult;
        }
        [SerializeField] RectTransform root;
        [SerializeField] GameObject mapPreview, endPanel;
        [SerializeField] TextMeshProUGUI rank, rating;
        [SerializeField] Button menu;
        [SerializeField] EdictCard[] edicts;
        [SerializeField] SeasonSummary seasonDialog;
        [SerializeField] SoloSummary soloDialog;
        bool DialogOpen => seasonDialog.gameObject.activeSelf || soloDialog.gameObject.activeSelf;
        GameObject reviewedDialog;
        bool reviewing => reviewedDialog != null;
        bool ready;
        SeasonProgress Progress => deck.seasonManager.Progress;

        IEnumerator Start()
        {
            while (scores.Context == null || !preview.Ready) yield return null;
            var grid = FindAnyObjectByType<GridManager>();
            inspector = new ScoreInspector(scores, (RectTransform)mapPreview.transform, edicts[0].Style, edicts, exploration.TitleArea);
            Viewport = new MapViewport(Camera.main, grid, (RectTransform)mapPreview.transform);
            BoardInput = new MapInput(Viewport, preview, deck, GetComponentInParent<Canvas>(), () => leaving || ReviewingSeason || DialogOpen || reviewing || ExampleOpen || inspector.Locked);
            menu.onClick.AddListener(ExitSession);
            actions.Bind(preview, Act);
            foreach (var card in edicts)
            {
                card.Inspector = inspector;
                card.Requested += RequestExample;
                card.Bind(scores, deck.seasonManager);
            }
            seasonDialog.Bind(() => ReviewMap(seasonDialog.gameObject));
            soloDialog.Bind(() => ReviewMap(soloDialog.gameObject), NewGame, ExitSession);
            scores.Changed += ShowResult;
            ShowResult();
            header.Bind(deck.seasonManager);
            var mode = DeskElements.Label(header.transform, edicts[0].Style, "Mode", .42f, .66f, .31f, .29f,
                GameText.Get(SessionConfig.Assisted ? "game.assisted" : "game.classic"));
            mode.color = edicts[0].Style.text;
            if (SessionConfig.Assisted)
            {
                forecast = new MoveForecast(scores);
                subtotal = DeskElements.Label(header.transform, edicts[0].Style, "SeasonTotal", .42f, .04f, .31f, .3f, "");
                subtotal.color = edicts[0].Style.text;
                estimate = DeskElements.Label(header.transform, edicts[0].Style, "MoveDelta", .61f, .66f, .12f, .29f, "");
                estimate.color = edicts[0].Style.summer;
                mode.rectTransform.anchorMax = new Vector2(.61f, .95f);
            }
            counter.Bind(scores);
            counter.BindSources(edicts[0].Style, key =>
            {
                if (DialogOpen || reviewing || leaving) return;
                if (ExampleOpen) source.CloseExample();
                inspector.Toggle(key, Progress.Current);
            });
            scoreBar.Bind(scores);
            history = new SeasonReview(GetComponentInParent<Canvas>().rootCanvas.transform, scores, edicts[0].Style, CloseHistory);
            scoreBar.BindHistory(season => OpenHistory(season, (Edicts)season));
            seasonDialog.BindHistory(OpenHistory);
            ready = true;
            board = new BoardAppearance(grid);
            deck.BeginSaving();
            ShowCard();
            if (deck.Tutorial != null)
                tutorial.Bind(deck, actions.Primary, ExitSession);
        }

        void ShowCard()
        {
            exploration.Refresh(deck, preview, true);
            endPanel.SetActive(Progress.Finished);
            if (!Progress.Finished) return;
            rank.text = scores.Result.Title;
            rating.text = GameText.Format("game.rating", scores.Result.Rating);
        }

        [SerializeField] TutorialOverlay tutorial;
        bool leaving;
        int lastDrawFrame = -1;

        void ExitSession()
        {
            if (leaving) return;
            if (!deck.LeaveResults()) return;
            leaving = true;
            SceneManager.LoadScene("MainMenu");
        }

        void Update()
        {
            if (!ready || leaving || ModePicker.Open) return;
            if (ReviewingSeason)
            {
                history.Resize();
                if (Input.GetKeyDown(KeyCode.Escape)) CloseHistory();
                return;
            }
            Viewport.Refresh();
            inspector.Tick(Progress.Current, deck.Tutorial?.Step, DialogOpen || reviewing);
            if (ExampleOpen)
            {
                if (DialogOpen || Input.GetKeyDown(KeyCode.Escape) ||
                    (Input.GetMouseButtonDown(0) && !RectTransformUtility.RectangleContainsScreenPoint(
                        (RectTransform)source.transform, Input.mousePosition)))
                    source.CloseExample();
                return;
            }
            if (ScorePinned && Input.GetKeyDown(KeyCode.Escape))
            {
                inspector.Clear();
                return;
            }
            BoardInput.Tick();
            if (Input.GetKeyDown(KeyCode.Space)) PrimaryShortcut();
        }

        public void PrimaryShortcut()
        {
            if (ready && !leaving) Act();
        }

        void Act()
        {
            if (leaving || ReviewingSeason || inspector.Locked || ExampleOpen) return;
            if (deck.Tutorial != null)
            {
                if (!deck.Allows(GameCommand.Draw)) return;
                deck.DrawCard();
                ShowCard();
                tutorial.Refresh();
                return;
            }
            if (reviewing)
            {
                reviewedDialog.SetActive(true);
                reviewedDialog = null;
                return;
            }
            if (DialogOpen) return;
            if (!actions.Primary.interactable) return;
            if (Progress.Finished) return;
            if (exploration.Selecting) { preview.ConfirmPending(); return; }
            if (exploration.Ambush) { exploration.DismissAmbush(); ShowCard(); return; }
            if (Progress.AtLimit)
            {
                var ended = Progress.Current;
                if (!deck.EndSeason()) return;
                if (!Progress.Finished) seasonDialog.Show(scores.Context, ended, Progress.Current);
                ShowCard();
                return;
            }
            if (!deck.Allows(GameCommand.Draw) || lastDrawFrame == Time.frameCount) return;
            lastDrawFrame = Time.frameCount;
            deck.DrawCard();
            ShowCard();
        }

        void ReviewMap(GameObject dialog)
        {
            reviewedDialog = dialog;
            dialog.SetActive(false);
        }

        void ShowResult()
        {
            if (scores.Result == null) return;
            ShowCard();
            soloDialog.Show(scores.Result, scores.Context);
        }

        void NewGame()
        {
            if (leaving) return;
            ModePicker.Show(GetComponentInParent<Canvas>(), edicts[0].Style);
        }

        private Image saveWarning;

        void LateUpdate()
        {
            if (ready && deck.SaveFailed && !saveWarning)
            {
                var style = edicts[0].Style;
                saveWarning = DeskElements.Add<Image>(root, "SaveWarning", .24f, .88f, .52f, .08f);
                saveWarning.color = style.normal;
                DeskElements.Label(saveWarning.transform, style, "Message", .02f, .05f, .96f, .9f,
                    GameText.Get("save.writeError")).color = style.text;
            }
            if (saveWarning) saveWarning.gameObject.SetActive(deck.SaveFailed);
            if (!ready || ReviewingSeason) return;
            Viewport.Refresh();
            exploration.Refresh(deck, preview);
            exploration.UpdateSelection();
            board.Refresh(preview.RequiresRuins);
            actions.Refresh(deck, preview, exploration, reviewing);
            UpdateAssistance();
            counter.ShowPenalty(inspector.InspectingMonsters || SessionConfig.Assisted
                ? scores.Preview(Progress.Current)[Edicts.Monsters].Total : null);
            actions.SetLocked(inspector.Locked || ExampleOpen);
            exploration.SetLocked(inspector.Locked || ExampleOpen);
        }
    }
}
