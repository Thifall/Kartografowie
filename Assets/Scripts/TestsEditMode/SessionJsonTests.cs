using Kartografowie.General;
using NUnit.Framework;

namespace Kartografowie.TestsEditorMode
{
    public class SessionJsonTests
    {
        [TestCase(""), TestCase("{"), TestCase("null"), TestCase("{}")]
        public void RejectsIncompleteDocument(string json)
        {
            Assert.AreEqual(SlotStatus.Damaged, SessionJson.Read(json, out var value));
            Assert.IsNull(value);
        }

        [Test]
        public void StateAndOrderingSurviveRoundTrip()
        {
            var data = new SessionData
            {
                seed = uint.MaxValue, deckState = 4000000000, phase = "Draw", map = "map-a",
                currentCard = "", season = "Spring", board = new string[0], edicts = new string[0],
                drawn = new string[0], remaining = new[] { "ruins", "city", "ruins" },
                ambushPool = new string[0], history = new SessionData.SeasonData[0],
                awards = new SessionData.CoinData[0]
            };
            var json = SessionJson.Write(data);
            Assert.AreEqual(SlotStatus.Ready, SessionJson.Read(json, out var value));
            Assert.AreEqual(json, SessionJson.Write(value));
        }
    }
}
