using UnityEngine;

namespace Kartografowie.Assets.Scripts.Grid.Runtime
{
    [DefaultExecutionOrder(-100)]
    public class LayoutSetup : MonoBehaviour
    {
        public GameObject[] mapVariants;

        void Start()
        {
            if (mapVariants.Length == 0)
            {
                Debug.LogError("No map variants available.");
                return;
            }

            int randomIndex = Random.Range(0, mapVariants.Length);

            GameObject selectedMap = Instantiate(mapVariants[randomIndex], gameObject.transform);

            Debug.Log($"Selected map: {selectedMap.name}");
        }
    }
}
