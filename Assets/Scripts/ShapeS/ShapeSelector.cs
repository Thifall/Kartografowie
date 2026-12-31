using UnityEngine;

namespace Kartografowie.Shapes
{
    public class ShapeSelector : MonoBehaviour
    {

        public ShapeSelectedEventSO shapeSelectedEvent;
        public ForceSingleSquareEventSO ForceSingleSquareEvent;
        public Transform previewParent;
        [SerializeField] private GameObject singleSquare;
        public ShapeDefinition SingleDefinition;
        public GameObject SingleSquare => singleSquare;
        private GameObject currentGhostShape;
        private bool shapeWasForced;

        private void OnEnable()
        {
            shapeSelectedEvent.OnShapeSelected += UpdateSelectedShape;
            ForceSingleSquareEvent.OnForceSingleSquare += OnForceSingleSquare;
        }

        private void OnDisable()
        {
            shapeSelectedEvent.OnShapeSelected -= UpdateSelectedShape;
            ForceSingleSquareEvent.OnForceSingleSquare -= OnForceSingleSquare;
        }

        private void OnForceSingleSquare()
        {
            currentGhostShape = singleSquare;
            shapeWasForced = true;
        }

        private void UpdateSelectedShape(GameObject prefab)
        {
            if (shapeWasForced) { return; }
            currentGhostShape = prefab;
        }

        public void ResetShape()
        {
            currentGhostShape = null;
            shapeWasForced = false;
        }

        public GameObject GetSelectedShape()
        {
            return currentGhostShape;
        }
    } 
}
