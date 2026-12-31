using System.Collections.Generic;
using UnityEngine;

namespace Kartografowie.Shapes
{
    public sealed class ShapeView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer cell;
        [SerializeField] private Color allowed = new Color(1, 1, 1, .5f);
        [SerializeField] private Color blocked = Color.red;
        private readonly List<SpriteRenderer> pool = new();

        public void Show(ShapeDefinition shape, ShapePose pose, float spacing, bool legal)
        {
            while (pool.Count < shape.Cells.Count) pool.Add(Instantiate(cell, transform));
            for (int i = 0; i < pool.Count; i++)
            {
                var part = pool[i];
                bool visible = i < shape.Cells.Count;
                if (part.gameObject.activeSelf != visible) part.gameObject.SetActive(visible);
                if (!visible) continue;
                var offset = pose.Map(shape.Cells[i], shape.Pivot) - pose.Position;
                part.transform.localPosition = (Vector2)offset * spacing;
                part.color = legal ? allowed : blocked;
            }
        }
    }
}
