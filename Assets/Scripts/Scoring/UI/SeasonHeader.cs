using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class SeasonHeader : MonoBehaviour
    {
        [SerializeField] private DeskStyle style;
        [SerializeField] private TextMeshProUGUI time;
        [SerializeField] private Image fill;
        public string Caption => time.text;
        public float Fraction => fill.rectTransform.anchorMax.x;
        private SeasonManager source;

        public void Bind(SeasonManager manager)
        {
            OnDisable();
            source = manager;
            if (isActiveAndEnabled) OnEnable();
        }

        private void OnEnable()
        {
            if (!source) return;
            source.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (source) source.Changed -= Refresh;
        }

        private void Refresh()
        {
            var progress = source.Progress;
            int season = (int)progress.Current;
            time.text = $"{GameText.Season(season)}    {progress.Elapsed}/{progress.Limit}";
            fill.color = style.SeasonColor(season);
            float ratio = Mathf.Clamp01((float)progress.Elapsed / progress.Limit);
            CartographerDesk.Place(fill.rectTransform, 0, 0, ratio, 1);
        }
    }
}
