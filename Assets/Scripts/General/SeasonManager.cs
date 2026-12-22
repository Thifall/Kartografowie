using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.General
{
    public sealed class SeasonProgress
    {
        private static readonly int[] Limits = { 8, 8, 7, 6 };
        public Seasons Current { get; private set; }
        public int Elapsed { get; private set; }
        public int Limit => Limits[(int)Current];
        public bool Finished { get; private set; }
        public bool AtLimit => !Finished && Elapsed >= Limit;

        public void Add(int cost)
        {
            if (cost < 0) throw new System.ArgumentOutOfRangeException(nameof(cost));
            if (!Finished) Elapsed += cost;
        }

        public bool Advance()
        {
            if (!AtLimit) return false;
            if (Current == Seasons.Winter) Finished = true;
            else
            {
                Current++;
                Elapsed = 0;
            }
            return true;
        }
    }

    public class SeasonManager : MonoBehaviour
    {
        public TextMeshProUGUI ProgressText;
        public TextMeshProUGUI SeasonText;
        public SeasonEndEventSO seasonEndEvent;
        public Image seasonProgressFill;
        public Slider seasonProgressSlider;
        public SeasonProgress Progress { get; } = new();

        private void Start() => Refresh();

        public void ProgressSeason(int cardProgress)
        {
            Progress.Add(cardProgress);
            Refresh();
        }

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

        internal bool IsSeasonOver() => Progress.AtLimit;

        internal void NextSeason()
        {
            var ending = Progress.Current;
            if (!Progress.Advance()) return;
            Refresh();
            seasonEndEvent.RaiseEvent(ending, Progress.Finished);
        }
    }
}
