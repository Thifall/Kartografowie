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
        public GameObject[] availableShapes; // Prefaby dostêpnych kszta³tów
        public Sprite[] ShapeIcons;
        public CellType[] availableTerrains; // Dostêpne tereny do wyboru
        public bool bonusShape;
        public Sprite BackgroundImage;
        public bool IsRuins = false;
    }
}