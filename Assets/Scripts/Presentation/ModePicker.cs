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
        private GameObject options, confirmation;
        private CanvasGroup underlying;
        private GameObject returnFocus;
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
            picker.returnFocus = UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;
            if (canvas.GetComponentInChildren<MenuNavigation>() is MenuNavigation menu)
            {
                if (!menu.TryGetComponent(out picker.underlying))
                    picker.underlying = menu.gameObject.AddComponent<CanvasGroup>();
                picker.underlying.interactable = false;
            }
            picker.Build();
            Open = true;
        }

        private void Build()
        {
            var box = DeskElements.Add<Image>(transform, "Options", .23f, .29f, .54f, .42f);
            options = box.gameObject;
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
            classic.Select();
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
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (confirmation) Back();
                else Cancel();
            }
            if (!Input.GetKeyDown(KeyCode.Tab)) return;
            var buttons = GetComponentsInChildren<Button>();
            var current = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            int index = System.Array.FindIndex(buttons, b => b.gameObject == current);
            int step = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? -1 : 1;
            buttons[(index + step + buttons.Length) % buttons.Length].Select();
        }

        private void OnDisable() => Open = false;

        private void Cancel()
        {
            if (underlying) underlying.interactable = true;
            if (returnFocus) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(returnFocus);
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private void StartSession()
        {
            if (confirmation) return;
            var status = SessionConfig.LocalSlot.Read(out var previous);
            if (status == SlotStatus.Missing) { Launch(false); return; }
            options.SetActive(false);
            var box = DeskElements.Add<Image>(transform, "OverwriteDialog", .23f, .22f, .54f, .56f);
            confirmation = box.gameObject;
            box.color = style.text;
            string summary = previous == null ? ResumeHint.Error(status) : ResumeHint.Summary(previous);
            var warning = GameText.Get(previous == null ? "save.invalid" : previous.Finished ? "save.replaceResult" : "save.replace");
            DeskElements.Label(box.transform, style, "Warning", .05f, .34f, .9f, .61f, summary + "\n\n" + warning);
            DeskElements.Button(box.transform, style, "CancelOverwrite", .06f, .08f, .42f, .2f,
                GameText.Get("actions.cancel"), Back).Select();
            DeskElements.Button(box.transform, style, "ConfirmOverwrite", .52f, .08f, .42f, .2f,
                GameText.Get("save.start"), () => Launch(true));
        }

        private void Back()
        {
            confirmation.SetActive(false);
            Destroy(confirmation);
            confirmation = null;
            options.SetActive(true);
            (assisted ? assistant : classic).Select();
        }

        private void Launch(bool replace)
        {
            PlayerPrefs.SetInt(SessionConfig.AssistanceKey, assisted ? 1 : 0);
            PlayerPrefs.Save();
            Cancel();
            SessionConfig.Launch(assisted: assisted, replace: replace);
        }
    }
}
