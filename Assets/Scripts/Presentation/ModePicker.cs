using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class ModePicker : MonoBehaviour
    {
        private bool assisted;
        private Button classic, assistant;
        private TextMeshProUGUI hint;
        private DeskStyle style;
        public static bool Open { get; private set; }

        public static void Show(Canvas canvas, DeskStyle theme)
        {
            if (Open) return;
            var shade = DeskElements.Add<Image>(canvas.rootCanvas.transform, "ModeSelection", 0, 0, 1, 1);
            shade.color = new Color(0, 0, 0, .65f);
            shade.raycastTarget = true;
            var picker = shade.gameObject.AddComponent<ModePicker>();
            picker.style = theme;
            picker.Build();
            Open = true;
        }

        private void Build()
        {
            var box = DeskElements.Add<Image>(transform, "Options", .23f, .29f, .54f, .42f);
            box.color = style.text;
            var parent = box.transform;
            DeskElements.Label(parent, style, "Title", .08f, .78f, .84f, .16f, GameText.Get("actions.new_game"));
            classic = DeskElements.Button(parent, style, "Classic", .06f, .49f, .42f, .21f,
                GameText.Get("game.classic"), () => Select(false));
            assistant = DeskElements.Button(parent, style, "Assisted", .52f, .49f, .42f, .21f,
                GameText.Get("game.assisted"), () => Select(true));
            hint = DeskElements.Label(parent, style, "ModeHint", .04f, .29f, .92f, .16f, "");
            DeskElements.Button(parent, style, "CancelMode", .06f, .06f, .42f, .18f,
                GameText.Get("actions.cancel"), Cancel);
            DeskElements.Button(parent, style, "StartMode", .52f, .06f, .42f, .18f,
                GameText.Get("actions.play"), StartSession);
            Select(PlayerPrefs.GetInt(SessionConfig.AssistanceKey, 0) == 1);
        }

        private void Select(bool value)
        {
            assisted = value;
            classic.image.color = assisted ? style.disabled : style.normal;
            assistant.image.color = assisted ? style.normal : style.disabled;
            hint.text = GameText.Get(assisted ? "game.assist_hint" : "game.classic_hint");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Cancel();
        }

        private void OnDisable() => Open = false;

        private void Cancel()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private void StartSession()
        {
            PlayerPrefs.SetInt(SessionConfig.AssistanceKey, assisted ? 1 : 0);
            PlayerPrefs.Save();
            Cancel();
            SessionConfig.Launch(assisted: assisted);
        }
    }
}
