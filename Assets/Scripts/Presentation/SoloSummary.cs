using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class SoloSummary : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI resultText;
        [SerializeField] private Button review, restart, menu;

        public void Bind(UnityAction reviewMap, UnityAction newGame, UnityAction exit)
        {
            review.onClick.AddListener(reviewMap);
            restart.onClick.AddListener(newGame);
            menu.onClick.AddListener(exit);
        }

        public void Show(SoloResult result, ScoringContext context = null)
        {
            gameObject.SetActive(true);
            string total = result.Total.ToString();
            string adjustment = result.Deduction.ToString();
            if (context != null)
            {
                total = string.Join(" + ", Enumerable.Range(0, 4).Select(i => context.SeasonTotal((Seasons)i))) + " = " + result.Total;
                adjustment = "(" + string.Join(" + ", Enumerable.Range(0, 4)
                    .Select(i => SoloResult.Value(context.Cards[(Edicts)i]))) + ") = -" + result.Deduction;
            }
            resultText.text = GameText.Format("game.result", result.Title, total, adjustment, result.Rating);
        }
    }
}
