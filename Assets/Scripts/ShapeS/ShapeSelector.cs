using UnityEngine;

namespace Kartografowie.Shapes
{
    public class ShapeSelector : MonoBehaviour
    {

        public ShapeSelectedEventSO shapeSelectedEvent;
        public ForceSingleSquareEventSO ForceSingleSquareEvent;
        public Transform previewParent;
        public ShapeDefinition SingleDefinition;
        private ShapeOption selected;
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
            selected = new ShapeOption(SingleDefinition);
            shapeWasForced = true;
        }

        private void UpdateSelectedShape(ShapeOption option)
        {
            if (shapeWasForced) { return; }
            selected = option;
        }

        public void ResetShape()
        {
            selected = null;
            shapeWasForced = false;
        }

        public ShapeOption GetSelectedShape()
        {
            return selected;
        }
    } 
}
