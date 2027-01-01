using System;
using Newtonsoft.Json;

namespace Kartografowie.General
{
    // One stable checkpoint. Board index = y * 11 + x. No scene references.
    [Serializable, JsonObject(MemberSerialization.Fields, ItemRequired = Required.Always)]
    public sealed class SessionData
    {
        public bool Finished => phase == nameof(TurnPhase.Finished);
        public int Limit => SeasonProgress.LimitFor((Seasons)Enum.Parse(typeof(Seasons), season));

        public int saveFormatVersion = 1;
        public int rulesVersion = 1;
        public int randomAlgorithmVersion = SessionRandom.Version;
        public uint seed, deckState;
        public string map, phase, season, currentCard;
        public int elapsed, score;
        public bool assisted, requiresRuins, forcedSquare;
        public string[] board, drawn, remaining, ambushPool, edicts;
        public CoinData[] awards;
        public SeasonData[] history;

        [Serializable, JsonObject(MemberSerialization.Fields, ItemRequired = Required.Always)]
        public sealed class CoinData
        {
            public string card;
            public int mountain;
        }

        // All scoring contributions can be evaluated from this board and
        // the first coinCount awards under the saved rules version.
        [Serializable, JsonObject(MemberSerialization.Fields, ItemRequired = Required.Always)]
        public sealed class SeasonData
        {
            public string[] board;
            public int coinCount, total;
        }
    }
}
