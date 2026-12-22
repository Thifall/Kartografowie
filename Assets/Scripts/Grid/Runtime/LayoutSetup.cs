using UnityEngine;

namespace Kartografowie.Assets.Scripts.Grid.Runtime
{
    [DefaultExecutionOrder(-100)]
    public class LayoutSetup : MonoBehaviour
    {
        public GameObject[] mapVariants; //warianty mapy

        void Start()
        {
            if (mapVariants.Length == 0)
            {
                Debug.LogError("Brak wariantów mapy do losowania!");
                return;
            }

            int randomIndex = Random.Range(0, mapVariants.Length);

            GameObject selectedMap = Instantiate(mapVariants[randomIndex], gameObject.transform);

            Debug.Log($"Wylosowano mapę: {selectedMap.name}");
        }
    }
}
