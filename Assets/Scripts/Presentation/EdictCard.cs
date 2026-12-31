using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.General;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class EdictCard : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private DeskStyle _style;
        [SerializeField] private Image _frame, _paper, _tag;
        [SerializeField] private TextMeshProUGUI _letter, _title, _description, _marker;
        [SerializeField] private Edicts _slot;
        [SerializeField] private ScoringExample[] examples;
        private ScoringExample example;
        private Button help;
        private TextMeshProUGUI calculation, total;
        private bool showingScore;

        internal void ShowCalculation(string terms, int points)
        {
            if (!calculation)
            {
                calculation = DeskElements.Label(transform, _style, "ScoreCalculation", .05f, .24f, .9f, .41f, "");
                total = DeskElements.Label(transform, _style, "ScoreTotal", .05f, .035f, .9f, .19f, "");
                total.fontStyle = FontStyles.Bold;
                calculation.alignment = TextAlignmentOptions.MidlineLeft;
                total.alignment = TextAlignmentOptions.MidlineRight;
            }
            calculation.text = terms;
            total.text = GameText.Format("game.sum", points);
            showingScore = true;
            UpdateContent();
        }

        internal void HideCalculation()
        {
            showingScore = false;
            UpdateContent();
        }

        private void UpdateContent()
        {
            bool details = showingScore && !ExampleOpen;
            _description.gameObject.SetActive(!details && !ExampleOpen);
            _marker.gameObject.SetActive(Active && !details && !ExampleOpen);
            if (!calculation) return;
            calculation.gameObject.SetActive(details);
            total.gameObject.SetActive(details);
        }

        private ExamplePanel panel;
        private GameObject focus;
        public bool ExampleOpen { get; private set; }
        public event System.Action<EdictCard> Requested;

        internal DeskStyle Style => _style;
        internal ScoreInspector Inspector { get; set; }
        public void OnPointerEnter(PointerEventData e)
        {
            if (Active && !ExampleOpen) Inspector?.Enter(_slot);
        }

        public void OnPointerExit(PointerEventData e) => Inspector?.Leave(_slot);

        public void OnPointerClick(PointerEventData e)
        {
            if (e.button != PointerEventData.InputButton.Left) return;
            if (!Active || ExampleOpen) Request(gameObject);
            else Inspector?.Toggle(_slot, _seasons.Progress.Current);
        }

        private void Request(GameObject source)
        {
            if (!example) return;
            if (!ExampleOpen) focus = source;
            Requested?.Invoke(this);
        }

        public void ToggleExample()
        {
            if (ExampleOpen) { CloseExample(); return; }
            if (!example) return;
            panel ??= new ExamplePanel(transform, _style, CloseExample);
            panel.Show(example);
            ExampleOpen = true;
            UpdateContent();
        }

        public void CloseExample()
        {
            if (!ExampleOpen) return;
            ExampleOpen = false;
            UpdateContent();
            panel.Hide();
            if (focus && EventSystem.current) EventSystem.current.SetSelectedGameObject(focus);
        }

        private void LateUpdate()
        {
            if (ExampleOpen) panel.Layout();
        }

        private ScoreManager _scores;
        private SeasonManager _seasons;
        public Edicts Slot => _slot;
        public bool Active { get; private set; }

        public void Bind(ScoreManager scores, SeasonManager seasons)
        {
            OnDisable();
            _scores = scores;
            _seasons = seasons;
            if (isActiveAndEnabled) OnEnable();
        }

        private void OnEnable()
        {
            if (!_seasons) return;
            _seasons.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            CloseExample();
            if (_seasons) _seasons.Changed -= Refresh;
        }

        public void Refresh()
        {
            if (!_scores || !_seasons || _scores.Context == null) return;
            var context = _scores.Context;
            Present(context.Cards[_slot], context.ActiveEdicts(_seasons.Progress.Current).Contains(_slot));
        }

        public void Present(ScoringRule rule, bool active)
        {
            CloseExample();
            _frame.raycastTarget = true;
            example = examples?.FirstOrDefault(item => item && item.RuleKey == rule.Key);
            if (!help)
            {
                help = DeskElements.Button(transform, _style, "Help", .88f, .705f, .095f, .24f, "?",
                    () => Request(help.gameObject));
                _title.rectTransform.anchorMax = new Vector2(.878f, _title.rectTransform.anchorMax.y);
            }
            help.gameObject.SetActive(example != null);
            _letter.text = _slot.EdictName();
            _title.text = rule.GetName();
            var caption = example ? GameText.Get(example.DescriptionKey) : rule.GetDescription();
            _description.text = System.Text.RegularExpressions.Regex.Replace(caption, @"\s+", " ");
            Active = active;
            if (!active) showingScore = false;
            UpdateContent();
            _frame.color = active ? _style.normal : _style.inactiveFrame;
            _tag.color = active ? DeskStyle.Tint("264933") : DeskStyle.Tint("926D4A");
            _paper.color = DeskStyle.Tint(active ? "FFF0D0" : "E5CBA4");
        }
    }
}
