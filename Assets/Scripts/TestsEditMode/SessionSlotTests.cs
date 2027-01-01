using System;
using System.IO;
using System.Linq;
using Kartografowie.General;
using Kartografowie.Assets.Scripts.Scoring.Core;
using NUnit.Framework;

namespace Kartografowie.TestsEditorMode
{
    public class SessionSlotTests
    {
        private string root;
        private SessionSlot slot;
        private SessionData data;

        [SetUp]
        public void SetUp()
        {
            root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            slot = new SessionSlot(root);
            data = new SessionData
            {
                seed = 7, deckState = 15, phase = "Draw", map = "map-a", currentCard = "", season = "Spring",
                board = Enumerable.Repeat("Default", 121).ToArray(),
                edicts = ScoreManager.RuleGroups().Select(g => g[0].Key).ToArray(),
                drawn = Array.Empty<string>(), history = Array.Empty<SessionData.SeasonData>(),
                remaining = "ruins city ruins farmland farmstead fishing_village forgotten_forest great_river orchard rift treetop_settlement village_stream wetlands goblin_attack".Split(' '),
                ambushPool = new[] { "bugbear_assault", "gnoll_raid", "kobold_charge" },
                awards = Array.Empty<SessionData.CoinData>()
            };
        }

        [TearDown]
        public void Clean()
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }

        [Test]
        public void FailedStagingPreservesPreviousBytes()
        {
            Assert.IsTrue(slot.Write(data));
            var path = Path.Combine(root, "Saves", "session.json");
            var bytes = File.ReadAllBytes(path);
            Directory.CreateDirectory(path + ".tmp");
            data.seed++;
            Assert.IsFalse(slot.Write(data));
            CollectionAssert.AreEqual(bytes, File.ReadAllBytes(path));
            Directory.Delete(path + ".tmp");
            Assert.IsTrue(slot.Write(data));
            Assert.AreEqual(1, Directory.GetFiles(Path.GetDirectoryName(path)).Length);
        }

        [Test]
        public void InvalidReplacementLeavesOriginalAlone()
        {
            Assert.AreEqual(SlotStatus.Missing, slot.Read(out _));
            Assert.IsTrue(slot.Write(data));
            var original = SessionJson.Write(data);
            data.board[0] = "unknown";
            Assert.IsFalse(slot.Write(data));
            Assert.AreEqual(SlotStatus.Ready, new SessionSlot(root).Read(out var restored));
            Assert.AreEqual(original, SessionJson.Write(restored));
            Assert.IsTrue(slot.Delete());
            Assert.AreEqual(SlotStatus.Missing, slot.Read(out _));
        }

        [TestCase("phase"), TestCase("card"), TestCase("size"), TestCase("rule")]
        public void BadStateCannotBeApplied(string problem)
        {
            if (problem == "phase") data.phase = "Resolving";
            if (problem == "card") data.remaining[1] = "invalid";
            if (problem == "size") data.board = new string[120];
            if (problem == "rule") data.edicts[1] = data.edicts[0];
            Assert.IsFalse(SessionValidation.Valid(data));
        }
    }
}
