using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class ScoreBar : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI[] totals;
        public string Caption(int index) => totals[index].text;
        private ScoreManager source;

        public void Bind(ScoreManager manager)
        {
            OnDisable();
            source = manager;
            if (isActiveAndEnabled) OnEnable();
        }

        public void BindHistory(System.Action<Seasons> open)
        {
            for (int i = 0; i < 4; i++)
            {
                var season = (Seasons)i;
                totals[i].raycastTarget = true;
                totals[i].gameObject.AddComponent<Button>().onClick.AddListener(() => open(season));
            }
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
            var context = source.Context;
            for (int i = 0; i < 4; i++)
            {
                var season = (Seasons)i;
                string total = context.Scores.ContainsKey((season, Edicts.Coins))
                    ? context.SeasonTotal(season).ToString() : "–";
                totals[i].text = GameText.Season(i) + "     " + total;
            }
            totals[4].text = GameText.Format("game.total", context.TotalScore);
        }
    }
}
