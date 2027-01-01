using Kartografowie.General;
using Kartografowie.Assets.Scripts.Scoring.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kartografowie
{
    public class MenuNavigation : MonoBehaviour
    {
        [SerializeField] private TutorialScenario _tutorial;

        [SerializeField] private DeskStyle style;
        [SerializeField] private UnityEngine.UI.Button resume;
        private SlotStatus status;
        private SessionData saved;

        private void Start()
        {
            status = SessionConfig.LocalSlot.Read(out saved);
            resume.interactable = status == SlotStatus.Ready;
            if (saved != null)
                resume.gameObject.AddComponent<ResumeHint>().Bind(style, ResumeHint.Summary(saved));
            resume.GetComponentInChildren<TMPro.TMP_Text>().text =
                GameText.Get(saved?.Finished == true ? "save.results" : "save.continue");
        }

        private void Update()
        {
            if (ModePicker.Open || !Input.GetKeyDown(KeyCode.Tab)) return;
            var buttons = System.Array.FindAll(GetComponentsInChildren<UnityEngine.UI.Button>(),
                button => button.IsInteractable() && button.isActiveAndEnabled);
            var events = UnityEngine.EventSystems.EventSystem.current;
            if (!events || buttons.Length == 0) return;
            int index = System.Array.FindIndex(buttons, b => b.gameObject == events.currentSelectedGameObject);
            bool reverse = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            if (index < 0 && reverse) index = 0;
            buttons[(index + (reverse ? -1 : 1) + buttons.Length) % buttons.Length].Select();
        }

        public void ResumeSession()
        {
            if (status == SlotStatus.Ready && !ModePicker.Open) SessionConfig.Resume();
        }

        public void StartSolo() => ModePicker.Show(FindAnyObjectByType<Canvas>(), style);

        public void StartTutorial()
        {
            if (!_tutorial)
            {
                Debug.LogError("Welcome: missing tutorial scenario.", this);
                return;
            }
            SessionConfig.Launch(_tutorial);
        }

        public void LoadScene(string sceneName)
        {
            // Logic to load a specific scene
            Debug.Log($"Loading scene: {sceneName}");
            SceneManager.LoadScene(sceneName);
        }

        public void ExitGame()
        {
            // Logic to exit the game
            Debug.Log("Exiting the game...");
            Application.Quit();
        }
    }
}
