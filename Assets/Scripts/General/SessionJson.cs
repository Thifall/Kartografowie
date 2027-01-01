using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Kartografowie.General
{
    public enum SlotStatus { Missing, Ready, Damaged, Incompatible, Unavailable }

    public static class SessionJson
    {
        public static string Write(SessionData data) => JsonConvert.SerializeObject(data);

        public static SlotStatus Read(string json, out SessionData data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(json)) return SlotStatus.Damaged;
            try
            {
                var document = JObject.Parse(json, new JsonLoadSettings
                {
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                });
                foreach (string key in new[] { "saveFormatVersion", "rulesVersion", "randomAlgorithmVersion" })
                    if (document[key]?.Type != JTokenType.Integer) return SlotStatus.Damaged;
                if ((int)document["saveFormatVersion"] != 1 || (int)document["rulesVersion"] != 1 ||
                    (int)document["randomAlgorithmVersion"] != SessionRandom.Version)
                    return SlotStatus.Incompatible;
                data = document.ToObject<SessionData>();
                return data == null ? SlotStatus.Damaged : SlotStatus.Ready;
            }
            catch (Exception ex) when (ex is JsonException || ex is FormatException || ex is OverflowException)
            {
                return SlotStatus.Damaged;
            }
        }
    }
}
