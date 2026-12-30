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
        private TextMeshProUGUI penalty;
        private int displayed;
        internal void BindSources(DeskStyle style, System.Action<Edicts> inspect)
        {
            var bar = coins.transform.parent;
            var count = coins.rectTransform;
            count.anchorMin = new Vector2(.775f, 0);
            count.anchorMax = new Vector2(.807f, 1);
            var icon = (RectTransform)coin.transform;
            icon.anchorMin = new Vector2(.742f, .26f);
            icon.anchorMax = new Vector2(.772f, .74f);
            var area = DeskElements.Add<Image>(bar, "InspectCoins", .737f, .14f, .07f, .72f);
            area.color = Color.clear;
            area.raycastTarget = true;
            area.gameObject.AddComponent<Button>().onClick.AddListener(() => inspect(Edicts.Coins));
            var monster = DeskElements.Add<Image>(bar, "InspectMonsters", .81f, .23f, .032f, .54f);
            monster.sprite = Generals.CellTypeIcons[CellType.Monster];
            monster.preserveAspect = true;
            monster.raycastTarget = true;
            monster.gameObject.AddComponent<Button>().onClick.AddListener(() => inspect(Edicts.Monsters));
            penalty = DeskElements.Label(bar, style, "Penalty", .842f, .14f, .03f, .72f, "");
            penalty.color = style.text;
        }

        internal void ShowPenalty(int? value)
        {
            if (penalty && lastPenalty != value)
            {
                lastPenalty = value;
                penalty.text = value?.ToString() ?? "";
            }
        }

        private int? lastPenalty;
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
            coin.ResetTrigger(BonusCoinSpin.Trigger);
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
            coin.SetTrigger(BonusCoinSpin.Trigger);
            pending--;
        }
    }
}
