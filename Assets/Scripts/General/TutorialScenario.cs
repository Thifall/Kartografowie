using System;
using System.Linq;
using Kartografowie.Assets.Scripts.Grid.Runtime;
using Kartografowie.Assets.Scripts.Scoring.Core;
using Kartografowie.Cards;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kartografowie.General
{
    // Only the menu request crosses a scene boundary. Consume it before any Start runs.
    public static class SessionConfig
    {
        private static TutorialScenario _pending;
        public static SessionSlot Slot { get; set; }
        public static bool Persistent { get; private set; }
        internal static bool ReplaceApproved { get; private set; }
        private static bool pendingApproval;
        private static bool requested;
        private static SessionData pendingRestore;
        internal static SessionData Restore { get; private set; }

        public static SlotStatus Resume()
        {
            var status = LocalSlot.Read(out var data);
            if (status != SlotStatus.Ready) return status;
            Prepare(data.assisted, seed: data.seed);
            pendingRestore = data;
            requested = true;
            SceneManager.LoadScene("Gameplay");
            return SlotStatus.Ready;
        }
        public static SessionSlot LocalSlot => Slot ??= new SessionSlot(Application.persistentDataPath);

        private static bool pendingAssistance;
        private static uint? pendingSeed;
        public static SessionRolls Rolls { get; private set; } = new SessionRolls(1);
        public static bool Assisted { get; private set; }
        public const string AssistanceKey = "Gameplay.Assisted";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            _pending = null;
            pendingRestore = Restore = null;
            Slot = null;
            Persistent = requested = false;
            Assisted = pendingAssistance = false;
            pendingSeed = null;
        }

        public static void Launch(TutorialScenario tutorial = null, bool assisted = false, bool replace = false)
        {
            Prepare(assisted, tutorial);
            pendingApproval = replace;
            requested = tutorial == null;
            SceneManager.LoadScene("Gameplay");
        }

        public static void Prepare(bool assisted, TutorialScenario tutorial = null, uint? seed = null)
        {
            pendingRestore = null;
            requested = false;
            pendingApproval = false;
            pendingSeed = seed;
            pendingAssistance = tutorial != null || assisted;
            _pending = tutorial;
        }

        internal static TutorialScenario Consume()
        {
            var seed = pendingSeed ?? BitConverter.ToUInt32(Guid.NewGuid().ToByteArray(), 0);
            Restore = pendingRestore;
            pendingRestore = null;
            Rolls = new SessionRolls(seed == 0 ? 1u : seed, Restore?.deckState);
            pendingSeed = null;
            Assisted = pendingAssistance;
            pendingAssistance = false;
            ReplaceApproved = pendingApproval;
            pendingApproval = false;
            Persistent = requested && !_pending;
            requested = false;
            var scenario = _pending;
            _pending = null;
            return scenario;
        }
    }

    [CreateAssetMenu(menuName = "Gameplay/Tutorial Scenario")]
    public sealed class TutorialScenario : ScriptableObject
    {
        [SerializeField] private int _mapIndex;
        [SerializeField] private string[] _edictKeys;
        [SerializeField] private DiscoveryCard[] _cards;
        [SerializeField] private string _expectedFirstCard;

        public void ValidateDraw()
        {
            if (_cards == null || _cards.Length == 0 || _cards.Any(c => !c) ||
                _cards[0].CardId != _expectedFirstCard || _cards[0].IsRuins || _cards[0] is AmbushCard ||
                _cards[0].Options == null || _cards[0].Options.Length == 0 ||
                _cards[0].Options.Any(shape => shape == null || !shape.Definition) ||
                _cards[0].availableTerrains == null || _cards[0].availableTerrains.Length == 0)
                throw new InvalidOperationException($"DrawFirstCard: invalid card sequence for {_expectedFirstCard}.");
        }

        internal TutorialController Configure(DeckManager deck, LayoutSetup layout, ScoreManager score)
        {
            if (!layout || !score || layout.mapVariants == null || _mapIndex < 0 || _mapIndex >= layout.mapVariants.Length || !layout.mapVariants[_mapIndex])
                throw new InvalidOperationException("Welcome: invalid map index.");
            var groups = ScoreManager.RuleGroups();
            var rules = groups.SelectMany(group => group).ToDictionary(rule => rule.Key);
            if (_edictKeys == null || _edictKeys.Length != 4 || _edictKeys.Any(k => string.IsNullOrEmpty(k) || !rules.ContainsKey(k)) ||
                groups.Any(group => group.Count(rule => _edictKeys.Contains(rule.Key)) != 1))
                throw new InvalidOperationException("Welcome: expected one edict per family.");
            ValidateDraw();

            layout.mapVariants = new[] { layout.mapVariants[_mapIndex] };
            score.InitialDeal = _edictKeys.Select(key => rules[key]).ToArray();
            deck.UseOrderedDeck(_cards);
            return new TutorialController(_expectedFirstCard);
        }
    }
}
