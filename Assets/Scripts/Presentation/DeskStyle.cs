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

        [Header("Score overlay")]
        public Color scoreLine = new Color32(255, 240, 204, 255);
        public Color scorePenalty = new Color32(255, 110, 108, 255);
        public Color scoreBacking = new Color32(56, 37, 27, 255);
        [Min(1)] public float backingWidth = 2;
        [Min(1)] public float lineWidth = 3;
        [Min(0)] public float hoverDelay = .18f;
        [Min(0)] public float transition = .12f;
        [Range(0, 20)] public int labelLimit = 8;
        public TMP_FontAsset font;
        public Material labelMaterial;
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
