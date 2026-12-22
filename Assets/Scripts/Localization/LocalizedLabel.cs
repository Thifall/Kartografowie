using TMPro;
using UnityEngine;

namespace Kartografowie
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    [DisallowMultipleComponent]
    public sealed class LocalizedLabel : MonoBehaviour
    {
        [SerializeField] private string _key;
        private void Awake() => GetComponent<TextMeshProUGUI>().text = GameText.Get(_key);
    }
}
