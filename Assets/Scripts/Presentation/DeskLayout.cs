using UnityEngine;
using UnityEngine.UI;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    internal static class DeskLayout
    {
        // Coordinates are fractions of the parent measured from the top left.
        internal static void Place(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = new Vector2(x, 1-y-h);
            r.anchorMax = new Vector2(x+w, 1-y);
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        internal static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, string color = null)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.gameObject.layer = parent.gameObject.layer;
            Place(rect, x, y, w, h);
            if (color != null)
            {
                var image = rect.gameObject.AddComponent<Image>();
                image.color = DeskStyle.Tint(color);
                image.raycastTarget = false;
            }
            return rect;
        }
    }
}
