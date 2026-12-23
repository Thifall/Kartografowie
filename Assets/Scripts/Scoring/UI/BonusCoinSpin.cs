using Kartografowie.Cards.UI;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    [RequireComponent(typeof(Animator))]
    public sealed class BonusCoinSpin : MonoBehaviour
    {
        private float _elapsed;
        private Animator _animator;
        private void Awake() => _animator = GetComponent<Animator>();
        private void OnDisable() => _elapsed = 0;
        private void Update()
        {
            _elapsed += Time.deltaTime;
            if (_elapsed < 2f) return;
            _elapsed %= 2f;
            _animator.SetTrigger(CardUI.SpinTrigger);
        }
    }
}
