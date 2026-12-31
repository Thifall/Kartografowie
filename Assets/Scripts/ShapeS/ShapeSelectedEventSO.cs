using UnityEngine;
using System;

namespace Kartografowie.Shapes
{
    [CreateAssetMenu(menuName = "Events/Shape Selected Event")]
    public class ShapeSelectedEventSO : ScriptableObject
    {
        public event Action<ShapeOption> OnShapeSelected;

        public void RaiseEvent(ShapeOption option)
        {
            OnShapeSelected?.Invoke(option);
        }
    } 
}
