using Kartografowie.Shapes;
using Kartografowie.General;
using UnityEngine;

namespace Kartografowie.Cards
{
    [CreateAssetMenu(fileName = "NewCard", menuName = "Cards/New Card")]
    public class DiscoveryCard : ScriptableObject
    {
        [SerializeField] private string _cardId;
        public string CardId => _cardId;
        public string CardName => GameText.Get("cards." + _cardId);
        public int TimeValue;
        public ShapeOption[] Options = System.Array.Empty<ShapeOption>();

#if UNITY_EDITOR
        protected void OnValidate()
        {
            var ids = new System.Collections.Generic.HashSet<string>();
            foreach (var option in Options)
            {
                if (option == null) continue;
                if (string.IsNullOrWhiteSpace(option.OptionId) || !ids.Add(option.OptionId))
                {
                    option.ResetId();
                    ids.Add(option.OptionId);
                }
            }
        }
#endif
        public GameObject[] availableShapes;
        public Sprite[] ShapeIcons;
        public CellType[] availableTerrains;
        public bool bonusShape;
        public Sprite BackgroundImage;
        public bool IsRuins = false;
    }
}