using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class SeasonSummary : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI title, total, nextText;
        [SerializeField] private ScoreRow[] rows;
        [SerializeField] private Button review, advance;

        private Seasons shown;
        public void BindHistory(System.Action<Seasons, Edicts> open)
        {
            for (int i = 0; i < rows.Length; i++)
            {
                int index = i;
                var area = DeskElements.Add<Image>(rows[i].transform, "InspectRow", 0, 0, 1, 1);
                area.color = Color.clear;
                area.raycastTarget = true;
                area.gameObject.AddComponent<Button>().onClick.AddListener(() => open(shown,
                    index < 2 ? (Edicts)(((int)shown + index) % 4) : index == 2 ? Edicts.Coins : Edicts.Monsters));
            }
        }

        public void Bind(UnityAction reviewMap)
        {
            review.onClick.AddListener(reviewMap);
            advance.onClick.AddListener(() => gameObject.SetActive(false));
        }

        public void Show(ScoringContext context, Seasons ended, Seasons next)
        {
            shown = ended;
            gameObject.SetActive(true);
            title.text = GameText.Format("game.summary", GameText.Season((int)ended));
            int row = 0;
            foreach (var key in context.ActiveEdicts(ended))
                rows[row++].Present(context.Cards[key].GetName(), context.GetScore(ended, key));
            rows[row++].Present(GameText.Get("scoring.coins"), context.GetScore(ended, Edicts.Coins));
            rows[row].Present(GameText.Get("scoring.monsters"), context.GetScore(ended, Edicts.Monsters));
            total.text = GameText.Format("game.sum", context.SeasonTotal(ended));
            nextText.text = GameText.Format("actions.start_season", GameText.Season((int)next, true));
        }
    }
}
