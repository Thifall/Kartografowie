using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.General;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public sealed class CoinCounter : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI coins;
        [SerializeField] private Animator coin;
        private int displayed;
        private int pending;
        private ScoreManager source;

        public void Bind(ScoreManager manager)
        {
            OnDisable();
            source = manager;
            if (isActiveAndEnabled) OnEnable();
        }

        private void OnEnable()
        {
            if (!source) return;
            source.OnCoinAddedEvent.OnCoinAdded += Refresh;
            Restore();
        }

        private void OnDisable()
        {
            if (source) source.OnCoinAddedEvent.OnCoinAdded -= Refresh;
        }

        private void Restore()
        {
            pending = 0;
            coin.ResetTrigger(Kartografowie.Cards.UI.CardUI.SpinTrigger);
            coins.text = (displayed = source.Coins).ToString();
        }

        private void Refresh()
        {
            pending += Mathf.Max(0, source.Coins - displayed);
            coins.text = (displayed = source.Coins).ToString();
        }

        private void Update()
        {
            if (pending == 0 || coin.IsInTransition(0) ||
                !coin.GetCurrentAnimatorStateInfo(0).IsName("Idle")) return;
            coin.SetTrigger(Kartografowie.Cards.UI.CardUI.SpinTrigger);
            pending--;
        }
    }
}
