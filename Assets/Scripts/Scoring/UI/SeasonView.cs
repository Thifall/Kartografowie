using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class SeasonView : MonoBehaviour
    {
        public TextMeshProUGUI ProgressText;
        public TextMeshProUGUI SeasonText;
        public Image seasonProgressFill;
        public Slider seasonProgressSlider;

        [SerializeField] private SeasonManager _manager;
        private SeasonProgress Progress => _manager.Progress;

        private void OnEnable()
        {
            _manager.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => _manager.Changed -= Refresh;

        private void Refresh()
        {
            seasonProgressSlider.maxValue = Progress.Limit;
            seasonProgressSlider.value = Progress.Elapsed;
            ProgressText.text = GameText.Format("game.progress", Progress.Elapsed, Progress.Limit);
            SeasonText.text = GameText.Season((int)Progress.Current);
            switch (Progress.Current)
            {
                case Seasons.Spring: seasonProgressFill.color = Color.green; break;
                case Seasons.Summer: seasonProgressFill.color = Color.yellow; break;
                case Seasons.Autumn: seasonProgressFill.color = new Color(1f, 0.5f, 0f); break;
                case Seasons.Winter: seasonProgressFill.color = Color.cyan; break;
            }
        }

    }
}
