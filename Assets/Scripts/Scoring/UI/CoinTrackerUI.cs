using Kartografowie.Assets.Scripts.Scoring.Events;
using UnityEngine;
using Kartografowie.Cards.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    public class CoinTrackerUI : MonoBehaviour
    {
        public int _maxCoins = 14;
        private int _coinsFilled = 0;
        public OnCoinAddedEventSO onCoinAddedEvent;
        public GameObject InactiveCoinPrefab;
        public GameObject ActiveCoinPrefab;


        private void OnEnable()
        {
            onCoinAddedEvent.OnCoinAdded += OnCoinAdded;
            InitializeCoins();
            var manager = FindAnyObjectByType<Core.ScoreManager>();
            var count = manager ? Mathf.Min(manager.Coins, _maxCoins) : 0;
            while (_coinsFilled < count) Fill(false);
        }

        private void OnDisable()
        {
            onCoinAddedEvent.OnCoinAdded -= OnCoinAdded;
        }

        private void OnCoinAdded() => Fill(true);

        private void Fill(bool animate)
        {
            if (_coinsFilled >= _maxCoins)
            {
                return;
            }
            var toRemove = gameObject.transform.GetChild(_maxCoins - 1);
            if (toRemove != null)
            {
                // Destroy is deferred, but another coin may arrive in the same frame.
                toRemove.SetParent(null);
                Destroy(toRemove.gameObject);
            }
            var newCoin = Instantiate(ActiveCoinPrefab, gameObject.transform);
            newCoin.transform.SetSiblingIndex(_coinsFilled);
            if (animate) newCoin.GetComponent<Animator>().SetTrigger(CardUI.SpinTrigger);
            _coinsFilled++;
        }

        private void InitializeCoins()
        {
            _coinsFilled = 0;
            while (transform.childCount > 0)
            {
                var child = transform.GetChild(0);
                child.SetParent(null);
                Destroy(child.gameObject);
            }
            for (int i = 0; i < _maxCoins; i++)
            {
                var coin = Instantiate(InactiveCoinPrefab, gameObject.transform);
                coin.name = $"Coin {i + 1}";
            }
        }
    }
}
