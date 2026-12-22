using Kartografowie.General;
using Kartografowie.Shapes;
using Kartografowie.Terrains;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Cards.UI
{

    public class CardUI : MonoBehaviour
    {
        public CardDrawEventSO CardDrawEvent;
        public ShapeSelectedEventSO ShapeSelectedEvent;
        public TerrainSelectedEventSO TerrainSelectedEvent;
        public TextMeshProUGUI CardNameTextBox;
        public TextMeshProUGUI SeasonTimeValueTextBox;
        public Image BackgroundImage;
        public GameObject bonusShapeCoin;
        [System.Serializable]
        public struct TerrainBinding
        {
            public CellType terrain;
            public Button button;
        }

        [SerializeField] private TerrainBinding[] terrainBindings = System.Array.Empty<TerrainBinding>();
        public System.Collections.Generic.IReadOnlyList<TerrainBinding> TerrainBindings => terrainBindings;
        public Button TerrainButton(CellType type) => terrainBindings.First(b => b.terrain == type).button;
        public Button[] shapeButtons;

        private const float SpinInterval = 2f;
        private float elapsed;
        private Animator coinAnimator;
        public static readonly int SpinTrigger = Animator.StringToHash("triggerSpin");

        private void Awake()
        {
            if (bonusShapeCoin != null) coinAnimator = bonusShapeCoin.GetComponent<Animator>();
        }

        private void OnDisable() => elapsed = 0;

        private void Update()
        {
            if (coinAnimator == null || !coinAnimator.isActiveAndEnabled)
            {
                elapsed = 0;
                return;
            }

            elapsed += Time.deltaTime;
            if (elapsed < SpinInterval) return;
            elapsed %= SpinInterval;
            coinAnimator.SetTrigger(SpinTrigger);
        }

        public void SetupCardUI(DiscoveryCard card)
        {
            LoadCard(card);
        }

        public void ShowForcedSquare(GameObject prefab)
        {
            if (bonusShapeCoin != null) bonusShapeCoin.SetActive(false);
            SetShapes(new[] { prefab.GetComponent<Shape>().Icon }, new[] { prefab });
            SetTerrains(new[] { CellType.Forest, CellType.Field, CellType.Village, CellType.Water, CellType.Monster });
        }

        public void DisableChoices()
        {
            foreach (var binding in terrainBindings) binding.button.interactable = false;
            foreach (var button in shapeButtons) button.interactable = false;
        }

        private void LoadCard(DiscoveryCard card)
        {
            CardNameTextBox.text = card.CardName;
            SeasonTimeValueTextBox.text = card.TimeValue.ToString();
            BackgroundImage.sprite = card.BackgroundImage;
            if (!card.IsRuins)
            {
                SetTerrains(card.availableTerrains);
                SetShapes(card.ShapeIcons, card.availableShapes);
            }
            if (card.bonusShape)
            {
                if (bonusShapeCoin != null)
                {
                    bonusShapeCoin?.SetActive(true);
                }
            }
            else
            {
                if (bonusShapeCoin != null)
                {
                    bonusShapeCoin?.SetActive(false);
                }
            }
        }


        private void SetTerrains(CellType[] availableTerrains)
        {
            foreach (var binding in terrainBindings)
            {
                var button = binding.button;
                var type = binding.terrain;
                bool available = availableTerrains.Contains(type);
                button.gameObject.SetActive(available);
                button.onClick.RemoveAllListeners();
                if (available)
                    button.onClick.AddListener(() => TerrainSelectedEvent.RaiseEvent(type));
            }
        }

        private void SetShapes(Sprite[] icons, GameObject[] prefabs)
        {
            for (int i = 0; i < shapeButtons.Length; i++)
            {
                var button = shapeButtons[i];
                button.onClick.RemoveAllListeners();
                button.gameObject.SetActive(i < prefabs.Length);
                if (i >= prefabs.Length) continue;
                var prefab = prefabs[i];
                button.image.sprite = icons[i];
                button.onClick.AddListener(() => ShapeSelectedEvent.RaiseEvent(prefab));
            }
        }
    }
}
