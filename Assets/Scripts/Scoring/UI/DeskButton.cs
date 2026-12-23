using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    [ExecuteAlways, RequireComponent(typeof(Button))]
    public sealed class DeskButton : MonoBehaviour
    {
        [SerializeField] private DeskStyle _style;
        [SerializeField] private TextMeshProUGUI _label;
        public TextMeshProUGUI Label => _label;
        public Button Button => GetComponent<Button>();

        public void SetOption(bool selected)
        {
            var colors = Button.colors;
            var target = selected ? _style.normal : _style.option;
            if (colors.normalColor == target) return;
            colors.normalColor = colors.selectedColor = target;
            Button.colors = colors;
        }

        private void OnEnable() => Apply();
#if UNITY_EDITOR
        private void Update()
        {
            if (!Application.isPlaying) Apply();
        }
#endif
        private void Apply()
        {
            if (!_style || !_label) return;
            _label.font = _style.font;
            _label.fontSizeMax = _style.labelSize;
            _label.color = _style.text;
            var button = Button;
            var colors = button.colors;
            colors.normalColor = _style.normal;
            colors.highlightedColor = _style.highlighted;
            colors.selectedColor = _style.highlighted;
            colors.pressedColor = _style.pressed;
            colors.disabledColor = _style.disabled;
            button.image.color = Color.white;
            button.transition = Selectable.Transition.ColorTint;
            button.colors = colors;
        }
    }
}
