using Kartografowie.Shapes;
using System;
using UnityEngine;

namespace Kartografowie
{
    [CreateAssetMenu(fileName = "ShapeDrawnEventSO", menuName = "Events/Shape Drawn Event")]
    public class ShapeDrawnEventSO : ScriptableObject
    {
        public Action<ShapeOption> OnShapeDrawn;

        public void RaiseOnShapeDrawnEvent(ShapeOption shape)
        {
            OnShapeDrawn?.Invoke(shape);
        }
    }
}
