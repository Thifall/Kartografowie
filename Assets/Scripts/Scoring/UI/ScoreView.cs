using Kartografowie.Assets.Scripts.Scoring.Core;
using TMPro;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class ScoreView : MonoBehaviour
    {
        public TextMeshProUGUI TotalScore;
        [SerializeField] private ScoreManager _manager;
        private SoloResult _shown;

        private void OnEnable()
        {
            _manager.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => _manager.Changed -= Refresh;

        private void Refresh()
        {
            var result = _manager.Result;
            TotalScore.text = result == null
                ? GameText.Format("game.score", _manager.Context?.TotalScore ?? 0)
                : GameText.Format("game.solo", result.Rating);
            if (result == null || result == _shown) return;
            _shown = result;
            SoloSummary.Show(TotalScore, result);
        }
    }
}
