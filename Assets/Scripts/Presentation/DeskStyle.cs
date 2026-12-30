using TMPro;
using UnityEngine;

namespace Kartografowie.Assets.Scripts.Scoring.UI
{
    [CreateAssetMenu(menuName = "Gameplay/Desk Style")]
    public sealed class DeskStyle : ScriptableObject
    {
        internal static Color Tint(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        public TMP_FontAsset font;
        [Min(10)] public float labelSize = 30;
        public Color text = new Color32(255, 240, 208, 255);
        public Color normal = new Color32(38, 73, 51, 255);
        public Color highlighted = new Color32(55, 105, 74, 255);
        public Color pressed = new Color32(24, 45, 37, 255);
        public Color disabled = new Color32(93, 93, 89, 255);
        public Color option = new Color32(124, 81, 52, 255);
        public Color inactiveFrame = new Color32(186, 152, 112, 255);
        public Color spring = new Color32(172, 202, 104, 255);
        public Color summer = new Color32(240, 195, 84, 255);
        public Color autumn = new Color32(225, 141, 81, 255);
        public Color winter = new Color32(135, 198, 221, 255);

        public Color SeasonColor(int season) => season switch
        {
            0 => spring, 1 => summer, 2 => autumn, _ => winter
        };
    }
}
