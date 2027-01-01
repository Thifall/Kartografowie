using UnityEngine;

namespace Kartografowie.Assets.Scripts.Grid.Runtime
{
    [DefaultExecutionOrder(-100)]
    public class LayoutSetup : MonoBehaviour
    {
        public GameObject[] mapVariants;

        public string Variant { get; private set; }

        public string MapId { get; private set; }
        private GameObject firstMap;

        void Awake() => firstMap = mapVariants?.Length > 0 ? mapVariants[0] : null;

        void Start()
        {
            if (mapVariants.Length == 0)
            {
                Debug.LogError("No map variants available.");
                return;
            }

            var saved = Kartografowie.General.SessionConfig.Restore;
            int randomIndex = saved == null ? Kartografowie.General.SessionConfig.Rolls.Map.Range(0, mapVariants.Length)
                : saved.map == Kartografowie.General.SessionCatalog.MapA ? 0 : 1;

            MapId = mapVariants[randomIndex] == firstMap
                ? Kartografowie.General.SessionCatalog.MapA : Kartografowie.General.SessionCatalog.MapB;
            Variant = mapVariants[randomIndex].name;
            GameObject selectedMap = Instantiate(mapVariants[randomIndex], gameObject.transform);

            Debug.Log($"Selected map: {selectedMap.name}");
        }
    }
}
