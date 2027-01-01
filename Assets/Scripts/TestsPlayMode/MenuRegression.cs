using System.Collections;
using System.IO;
using Kartografowie.General;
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
        [UnityTest]
        public IEnumerator ExistingGameSurvivesCancellationAndResumesWithoutModePicker()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            Assert.IsFalse(GameObject.Find("ContinueButton").GetComponent<Button>().IsInteractable());
            SessionConfig.Launch(assisted: true);
            yield return ExpectScene("Gameplay");
            var file = Path.Combine(slotRoot, "Saves", "session.json");
            var original = File.ReadAllBytes(file);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var resume = GameObject.Find("ContinueButton").GetComponent<Button>();
            Assert.IsTrue(resume.IsInteractable());
            resume.Select();
            yield return null;
            var tip = GameObject.Find("ResumeHint");
            Assert.IsNotNull(tip);
            Assert.AreEqual(SlotStatus.Ready, SessionConfig.LocalSlot.Read(out var previous));
            Assert.AreEqual(ResumeHint.Summary(previous), tip.GetComponentInChildren<TMPro.TMP_Text>().text);
            Click(GameObject.Find("PlayButton").GetComponent<Button>());
            Click(GameObject.Find("Classic").GetComponent<Button>());
            Click(GameObject.Find("StartMode").GetComponent<Button>());
            yield return null;
            Assert.IsFalse(tip.activeSelf);
            StringAssert.Contains(ResumeHint.Summary(previous), GameObject.Find("Warning").GetComponent<TMPro.TMP_Text>().text);
            Click(GameObject.Find("CancelOverwrite").GetComponent<Button>());
            Click(GameObject.Find("CancelMode").GetComponent<Button>());
            yield return null;
            CollectionAssert.AreEqual(original, File.ReadAllBytes(file));
            Click(resume);
            yield return ExpectScene("Gameplay");
            Assert.IsTrue(SessionConfig.Assisted);
            CollectionAssert.AreEqual(original, File.ReadAllBytes(file));
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            Click(GameObject.Find("PlayButton").GetComponent<Button>());
            Click(GameObject.Find("Classic").GetComponent<Button>());
            Click(GameObject.Find("StartMode").GetComponent<Button>());
            var key = SessionConfig.AssistanceKey;
            bool hadPreference = PlayerPrefs.HasKey(key);
            int previousMode = PlayerPrefs.GetInt(key);
            try
            {
                Click(GameObject.Find("ConfirmOverwrite").GetComponent<Button>());
            }
            finally
            {
                if (hadPreference) PlayerPrefs.SetInt(key, previousMode);
                else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
            yield return ExpectScene("Gameplay");
            Assert.AreEqual(SlotStatus.Ready, SessionConfig.LocalSlot.Read(out var replacement));
            Assert.IsFalse(replacement.assisted);
        }

        [UnityTest]
        public IEnumerator ResumeErrorsAllowFocusButBlockActivation()
        {
            foreach (var sample in new[] { "{", "{\"saveFormatVersion\":99,\"rulesVersion\":1,\"randomAlgorithmVersion\":1}" })
            {
                string folder = Path.Combine(slotRoot, "Saves");
                Directory.CreateDirectory(folder);
                string file = Path.Combine(folder, "session.json");
                File.WriteAllText(file, sample);
                yield return SceneManager.LoadSceneAsync("MainMenu");
                yield return null;
                var button = GameObject.Find("ContinueButton").GetComponent<Button>();
                var events = EventSystem.current;
                var pointer = new PointerEventData(events);
                var hint = button.GetComponent<ResumeHint>();
                hint.OnPointerEnter(pointer);
                yield return null;
                var panel = GameObject.Find("ResumeHint");
                Assert.IsNotNull(panel);
                Assert.IsFalse(panel.GetComponent<Image>().raycastTarget);
                var key = sample.Length == 1 ? "save.damaged" : "save.incompatible";
                Assert.AreEqual(GameText.Get(key), panel.GetComponentInChildren<TMPro.TMP_Text>().text);
                button.Select();
                hint.OnPointerExit(pointer);
                button.OnSubmit(new BaseEventData(events));
                button.OnPointerClick(pointer);
                yield return null;
                Assert.IsTrue(panel.activeSelf);
                Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
                GameObject.Find("PlayButton").GetComponent<Button>().Select();
                yield return null;
                Assert.IsFalse(panel.activeSelf);
                Assert.AreEqual(sample, File.ReadAllText(file));
            }
        }
    }
}
