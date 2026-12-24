using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class ScoreRow : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI category, points;

        public void Present(string label, int value)
        {
            category.text = label;
            points.text = GameText.Format("game.points", value);
        }
    }
}
