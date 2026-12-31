using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.UI;
using Kartografowie.Cards;
using Kartografowie.General;
using Kartografowie.Assets.Scripts.Shapes;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Shapes;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Kartografowie.TestsPlayMode
{
    public partial class GameplayTests
    {
        private static IEnumerator ExpectScene(string expected)
        {
            for (int i = 0; i < 120 && SceneManager.GetActiveScene().name != expected; i++)
                yield return null;
            Assert.AreEqual(expected, SceneManager.GetActiveScene().name);
            for (int i = 0; i < 5; i++) yield return null;
        }

        private static void Click(Button button)
        {
            Assert.IsTrue(button.isActiveAndEnabled && button.IsInteractable(), button.name);
            button.onClick.Invoke();
        }

        [UnityTest]
        public IEnumerator AssistanceIsSavedOnlyOnConfirmation()
        {
            var key = SessionConfig.AssistanceKey;
            int previous = PlayerPrefs.GetInt(key, -1);
            try
            {
                PlayerPrefs.DeleteKey(key);
                yield return SceneManager.LoadSceneAsync("MainMenu");
                Click(GameObject.Find("PlayButton").GetComponent<Button>());
                Click(GameObject.Find("Assisted").GetComponent<Button>());
                Click(GameObject.Find("CancelMode").GetComponent<Button>());
                Assert.IsFalse(PlayerPrefs.HasKey(key));
                yield return null;
                Click(GameObject.Find("PlayButton").GetComponent<Button>());
                Click(GameObject.Find("Assisted").GetComponent<Button>());
                Click(GameObject.Find("StartMode").GetComponent<Button>());
                yield return ExpectScene("Gameplay");
                Assert.IsTrue(SessionConfig.Assisted);
                Assert.IsNotNull(GameObject.Find("SeasonTotal"));
                Assert.AreEqual(1, PlayerPrefs.GetInt(key));
                yield return SceneManager.LoadSceneAsync("MainMenu");
                Click(GameObject.Find("PlayButton").GetComponent<Button>());
                Assert.AreEqual(GameText.Get("game.assist_hint"), GameObject.Find("ModeHint").GetComponent<TMPro.TMP_Text>().text);
                Click(GameObject.Find("CancelMode").GetComponent<Button>());
            }
            finally
            {
                if (previous < 0) PlayerPrefs.DeleteKey(key);
                else PlayerPrefs.SetInt(key, previous);
                PlayerPrefs.Save();
            }
        }

        [UnityTest]
        public IEnumerator UnfinishedMenuItemsAreVisibleButRejectClickAndSubmit()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            foreach (var name in new[] { "TutorialButton", "SettingsButton" })
            {
                var button = GameObject.Find(name).GetComponent<Button>();
                Assert.IsTrue(button.isActiveAndEnabled, name);
                Assert.IsFalse(button.IsInteractable(), name);
                Assert.AreEqual(Selectable.Transition.ColorTint, button.transition);
                Assert.AreNotEqual(button.colors.normalColor, button.colors.disabledColor);
                button.OnPointerClick(new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left });
                button.OnSubmit(new BaseEventData(EventSystem.current));
                yield return null;
                Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            }
            Assert.IsTrue(GameObject.Find("PlayButton").GetComponent<Button>().IsInteractable());
            Assert.IsTrue(GameObject.Find("ExitButton").GetComponent<Button>().IsInteractable());
        }

        [UnityTest]
        public IEnumerator ExitingMidLessonDoesNotLockSolo()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            Find<MenuNavigation>().StartTutorial();
            yield return ExpectScene("Gameplay");
            Click(GameObject.Find("ContinueButton").GetComponent<Button>());
            Click(GameObject.Find("Menu").GetComponent<Button>());
            yield return ExpectScene("MainMenu");
            Click(GameObject.Find("PlayButton").GetComponent<Button>());
            Click(GameObject.Find("StartMode").GetComponent<Button>());
            yield return ExpectScene("Gameplay");
            Assert.IsNull(Find<DeckManager>().Tutorial);
            Assert.IsNull(GameObject.Find("TutorialOverlay"));
            Click(GameObject.Find("PrimaryActionButton").GetComponent<Button>());
            Assert.AreEqual(1, Find<DeckManager>().Drawn.Count);
        }

        [UnityTest]
        public IEnumerator TutorialReturnsToMenuTwice()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            string initial = null;
            for (int i = 0; i < 2; i++)
            {
                Find<MenuNavigation>().StartTutorial();
                yield return ExpectScene("Gameplay");
                var deck = Find<DeckManager>();
                Assert.AreEqual(GameMode.Tutorial, deck.GameMode);
                var state = Snapshot(Find<GridManager>()) + string.Join("|",
                    Find<ScoreManager>().Context.Cards.OrderBy(p => p.Key).Select(p => p.Value.Key));
                if (initial == null) initial = state;
                Assert.AreEqual(initial, state);
                var desk = Find<GameplayCoordinator>();
                var draw = GameObject.Find("PrimaryActionButton").GetComponent<Button>();
                var next = GameObject.Find("ContinueButton").GetComponent<Button>();
                CheckLayout("TutorialOverlay");
                Assert.IsFalse(draw.IsInteractable());
                draw.onClick.Invoke();
                desk.PrimaryShortcut();
                deck.DrawCard();
                Assert.AreEqual(0, deck.seasonManager.Progress.Elapsed);
                Assert.IsEmpty(deck.Drawn);
                Click(next);
                Click(next);
                Assert.AreEqual(TutorialStep.ExplainDraw, deck.Tutorial.Step);
                yield return new WaitForSecondsRealtime(.35f);
                Click(next);
                Assert.IsFalse(next.isActiveAndEnabled);
                Assert.IsFalse(deck.Tutorial.CardDrawn("unexpected"));
                Assert.AreEqual(TutorialStep.DrawFirstCard, deck.Tutorial.Step);
                if (i == 0) Click(draw);
                else desk.PrimaryShortcut();
                draw.onClick.Invoke();
                desk.PrimaryShortcut();
                Assert.AreEqual(1, deck.Drawn.Count);
                Assert.AreEqual("farmland", deck.CurrentCard.CardId);
                Assert.AreEqual(TutorialStep.Complete, deck.Tutorial.Step);
                Assert.IsFalse(deck.Allows(GameCommand.Place));
                Assert.IsFalse(deck.EndSeason());
                Find<ShapePreview>().ConfirmAt(Vector3.zero);
                Assert.IsFalse(Find<ShapePreview>().WasShapePlaced());
                yield return new WaitForSecondsRealtime(.35f);
                Click(next);
                yield return ExpectScene("MainMenu");
            }
            yield return SceneManager.LoadSceneAsync("Settings");
            yield return ExpectScene("Settings");
            Click(Object.FindObjectsByType<Button>().Single(b => b.onClick.GetPersistentEventCount()>0 &&
                b.onClick.GetPersistentMethodName(0) == "LoadScene"));
            yield return ExpectScene("MainMenu");
            Click(GameObject.Find("PlayButton").GetComponent<Button>());
            Click(GameObject.Find("StartMode").GetComponent<Button>());
            yield return ExpectScene("Gameplay");
            var manager = Find<DeckManager>();
            Assert.IsNull(manager.Tutorial);
            Assert.IsNull(GameObject.Find("TutorialOverlay"));
            Click(GameObject.Find("PrimaryActionButton").GetComponent<Button>());
            Assert.NotNull(manager.CurrentCard);
        }

        [UnityTest]
        public IEnumerator RenamedIconsStillSelectTheExactPrefab()
        {
            yield return Scenario(false, true);
            var deck = Find<DeckManager>();
            deck.DrawCard();
            var card = deck.CurrentCard;
            var original = card.ShapeIcons;
            var icons = card.ShapeIcons.Select(icon => Object.Instantiate(icon)).ToArray();
            try
            {
                card.ShapeIcons = icons;
                foreach (var icon in icons) icon.name = "same-test-name";

                yield return null;
                yield return null;
                var selector = Find<ShapeSelector>();
                Assert.AreEqual(2, icons.Length);
                for (int i = icons.Length - 1; i >= 0; i--)
                {
                    Click(GameObject.Find("Shape " + (i+1)).GetComponent<Button>());
                    Assert.AreSame(card.Options[i], selector.GetSelectedShape());
                }
            }
            finally
            {
                foreach (var icon in icons) Object.Destroy(icon);
                card.ShapeIcons = original;
            }
        }

        [UnityTest]
        public IEnumerator MissingPreviewBlocksDrawing()
        {
            var obj = new GameObject("DisconnectedDeck");
            var deck = obj.AddComponent<DeckManager>();
            LogAssert.Expect(LogType.Error, "DeckManager on DisconnectedDeck: missing ShapePreview reference.");
            yield return null;
            deck.DrawCard();
            Assert.IsFalse(deck.enabled);
            Assert.IsEmpty(deck.Drawn);
            Assert.IsNull(deck.CurrentCard);
            Object.Destroy(obj);
        }

        [UnityTest]
        public IEnumerator CoinTiming()
        {
            yield return Scenario(false, true);
            var deck = Find<DeckManager>();
            Time.timeScale = 1;
            var manager = Find<ScoreManager>();
            var bonus = new Kartografowie.Shapes.ShapeOption(null, true);
            manager.ShapeDrawnEvent.RaiseOnShapeDrawnEvent(bonus);
            manager.ShapeDrawnEvent.RaiseOnShapeDrawnEvent(bonus);
            Assert.AreEqual(2, manager.Coins);
            deck.DrawCard();
            yield return null;
            var card = Find<BonusCoinSpin>().GetComponent<Animator>();
            Assert.AreEqual("Shape 1", card.transform.parent.name);
            Assert.IsNull(GameObject.Find("Shape 2").GetComponentInChildren<BonusCoinSpin>());
            Assert.IsTrue(card.gameObject.activeInHierarchy);
            var first = Find<SeasonHeader>().GetComponentInChildren<Animator>();
            var animators = new[] {card, first};
            var starts = animators.Select(_ => new List<float>()).ToArray();
            var rotating = new bool[animators.Length];
            Time.timeScale = 1;
            float started = Time.time;
            while (Time.time - started < 7.2f)
            {
                yield return null;
                for (int i=0; i<animators.Length; i++)
                {
                    bool spin = animators[i].GetCurrentAnimatorStateInfo(0).IsName("GoldCoinRotation");
                    if (spin && !rotating[i]) starts[i].Add(Time.time - started);
                    rotating[i] = spin;
                }
            }
            Assert.AreEqual(3, starts[0].Count);
            for (int i=0; i<3; i++) Assert.AreEqual(2*(i+1), starts[0][i], .35f);
            Assert.AreEqual(2, starts[1].Count);
            Assert.IsFalse(rotating.Any(value => value));
            Assert.AreEqual("2", Find<CoinCounter>().GetComponent<TMPro.TMP_Text>().text);
            card.gameObject.SetActive(false);
            first.gameObject.SetActive(false);
            yield return null;
            card.gameObject.SetActive(true);
            first.gameObject.SetActive(true);
            yield return new WaitForSeconds(.4f);
            Assert.IsTrue(first.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            Assert.IsTrue(card.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            yield return new WaitForSeconds(1.8f);
            Assert.IsTrue(card.GetCurrentAnimatorStateInfo(0).IsName("GoldCoinRotation"));
            Assert.IsTrue(first.GetCurrentAnimatorStateInfo(0).IsName("Idle"));
            var preview = Find<ShapePreview>();
            var origin = Find<GridManager>().GetGridOriginTraverse();
            void Step(int i)
            {
                if (i % 2 == 0) preview.RotateShape();
                else preview.FlipShape();
                deck.SelectShape(deck.ShapeOptions[i % 2]);
                preview.Hover(origin);
            }
            for (int i = 0; i < 10; i++) Step(i);
            yield return null;
            int Before() => Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Length;
            int count = Before();
            var timer = new System.Diagnostics.Stopwatch();
            long start = System.GC.GetAllocatedBytesForCurrentThread();
            timer.Start();
            for (int i = 0; i < 100; i++) Step(i);
            timer.Stop();
            long bytes = System.GC.GetAllocatedBytesForCurrentThread() - start;
            int added = Before() - count;
            count = Before();
            for (int i = 0; i < 100; i++) preview.Hover(origin);
            Assert.AreEqual(count, Before());
            Debug.Log($"R06 {Application.unityVersion} {timer.Elapsed.TotalMilliseconds} ms {bytes} bytes {added} objects");
            Assert.IsTrue(deck.SelectShape(deck.ShapeOptions[1]));
            Assert.AreEqual("Shape 1", card.transform.parent.name);
        }
    }
}
