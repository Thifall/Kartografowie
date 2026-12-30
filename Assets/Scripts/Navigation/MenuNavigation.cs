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
