using System;
using System.Collections.Generic;
using UnityEngine;
using Kartografowie.Assets.Scripts.Scoring.UI;

namespace Kartografowie.Themes
{
    // Serialized values are stable. Append new roles without renumbering.
    public enum ThemeRole
    {
        Wood = 0,
        Paper = 1,
        Frame = 2,
        Grid = 3,
        Compass = 4,
        Quill = 5,
        Forest = 6,
        Water = 7,
        Village = 8,
        Farm = 9,
        Monster = 10,
        Mountain = 11,
        Flag = 12,
        Ruins = 13,
        RuinFrame = 14,
        Rift = 15,
        Time8 = 16,
        Time7 = 17,
        Time6 = 18,
        Coin = 19,
        ScoreSheet = 20,
        Spring = 21,
        Summer = 22,
        Autumn = 23,
        Winter = 24,
        PrimaryRest = 25,
        PrimaryHover = 26,
        PrimaryFocus = 27,
        PrimaryPress = 28,
        PrimaryDisabled = 29,
        SecondaryRest = 30,
        SecondaryHover = 31,
        SecondaryFocus = 32,
        SecondaryPress = 33,
        SecondaryDisabled = 34,
        DangerRest = 35,
        DangerHover = 36,
        DangerFocus = 37,
        DangerPress = 38,
        DangerDisabled = 39,
        UtilityRest = 40,
        UtilityHover = 41,
        UtilityFocus = 42,
        UtilityPress = 43,
        UtilityDisabled = 44,
        Menu = 45,
        ExplorationFace = 46,
        EdictFace = 47,
        CardBack = 48,
        ForestSeal = 49,
        FarmSeal = 50,
        VillageSeal = 51,
        MapSeal = 52,
        FallbackFull = 53,
        FallbackWide = 54,
        AmbushFace = 55,
        FarmsteadFull = 56,
        FarmsteadWide = 57,
    }

    [Serializable]
    public struct ThemeEntry
    {
        public ThemeRole role;
        public Sprite sprite;
    }

    [CreateAssetMenu(menuName = "Presentation/Theme")]
    public sealed class ThemeDefinition : ScriptableObject
    {
        public string id;
        public DeskStyle style;
        public ThemeEntry[] entries = Array.Empty<ThemeEntry>();

        public Dictionary<ThemeRole, Sprite> CreateIndex()
        {
            var index = new Dictionary<ThemeRole, Sprite>();
            foreach (var entry in entries) index.Add(entry.role, entry.sprite);
            return index;
        }

        public static ThemeRole Illustration(string cardId, bool wide)
        {
            if (cardId == "farmstead") return wide ? ThemeRole.FarmsteadWide : ThemeRole.FarmsteadFull;
            return wide ? ThemeRole.FallbackWide : ThemeRole.FallbackFull;
        }
    }
}
