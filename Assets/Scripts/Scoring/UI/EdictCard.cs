using System.Linq;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Assets.Scripts.Scoring.Rules;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class EdictCard : MonoBehaviour
    {
        [SerializeField] private DeskStyle _style;
        [SerializeField] private Image _frame, _paper, _tag;
        [SerializeField] private TextMeshProUGUI _letter, _title, _description, _marker;
        [SerializeField] private Edicts _slot;
        private ScoreManager _scores;
        private SeasonManager _seasons;
        public Edicts Slot => _slot;
        public bool Active => _marker.gameObject.activeSelf;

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
            _letter.text = _slot.EdictName();
            _title.text = rule.GetName();
            _description.text = System.Text.RegularExpressions.Regex.Replace(rule.GetDescription(), @"\s+", " ");
            _marker.gameObject.SetActive(active);
            _frame.color = active ? _style.normal : _style.inactiveFrame;
            _tag.color = active ? CartographerDesk.Tint("264933") : CartographerDesk.Tint("926D4A");
            _paper.color = CartographerDesk.Tint(active ? "FFF0D0" : "E5CBA4");
        }
    }
}
