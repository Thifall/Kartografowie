using System.Collections;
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
        DeckManager deck;
        ScoreManager scores;
        ShapePreview preview;
        BoardAppearance board;
        public MapViewport Viewport { get; private set; }
        public MapInput BoardInput { get; private set; }

        void OnDestroy()
        {
            if (scores) scores.Changed -= ShowResult;
            tutorial?.Dispose();
        }
        [SerializeField] RectTransform root, mapArea, content;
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
            deck = FindAnyObjectByType<DeckManager>();
            preview = FindAnyObjectByType<ShapePreview>();
            scores = FindAnyObjectByType<ScoreManager>();
            while (scores.Context == null || !preview.Ready) yield return null;
            var grid = FindAnyObjectByType<GridManager>();
            Viewport = new MapViewport(Camera.main, grid, (RectTransform)mapPreview.transform);
            BoardInput = new MapInput(Viewport, preview, deck, GetComponentInParent<Canvas>(), () => leaving || DialogOpen || reviewing);
            menu.onClick.AddListener(ExitSession);
            actions.Bind(preview, Act);
            foreach (var card in edicts) card.Bind(scores, deck.seasonManager);
            seasonDialog.Bind(() => ReviewMap(seasonDialog.gameObject));
            soloDialog.Bind(() => ReviewMap(soloDialog.gameObject), NewGame, ExitSession);
            scores.Changed += ShowResult;
            ShowResult();
            header.Bind(deck.seasonManager);
            counter.Bind(scores);
            scoreBar.Bind(scores);
            ready = true;
            board = new BoardAppearance(grid);
            ShowCard();
            if (deck.Tutorial != null)
                tutorial = new TutorialOverlay(deck, root, actions.Font, actions.Primary, ExitSession);
        }

        void ShowCard()
        {
            exploration.Refresh(deck, preview, true);
            endPanel.SetActive(Progress.Finished);
            if (!Progress.Finished) return;
            rank.text = scores.Result.Title;
            rating.text = GameText.Format("game.rating", scores.Result.Rating);
        }

        TutorialOverlay tutorial;
        bool leaving;
        int lastDrawFrame = -1;

        void ExitSession()
        {
            if (leaving) return;
            leaving = true;
            SceneManager.LoadScene("MainMenu");
        }

        void Update()
        {
            if (!ready || leaving) return;
            Viewport.Refresh();
            BoardInput.Tick();
            if (Input.GetKeyDown(KeyCode.Space)) PrimaryShortcut();
        }

        public void PrimaryShortcut()
        {
            if (ready && !leaving) Act();
        }

        void Act()
        {
            if (leaving) return;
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
            soloDialog.Show(scores.Result);
        }

        void NewGame()
        {
            if (leaving) return;
            leaving = true;
            SessionConfig.Launch();
        }

        void LateUpdate()
        {
            if (!ready) return;
            Viewport.Refresh();
            exploration.Refresh(deck, preview);
            exploration.UpdateSelection();
            board.Refresh(preview.RequiresRuins);
            actions.Refresh(deck, preview, exploration, reviewing);
        }
    }
}
