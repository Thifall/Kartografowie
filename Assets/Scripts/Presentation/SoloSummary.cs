using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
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

        public void Show(SoloResult result)
        {
            gameObject.SetActive(true);
            resultText.text = GameText.Format("game.result", result.Title, result.Total,
                result.Deduction, result.Rating);
        }
    }
}
