using System.Collections.Generic;
using Kartografowie.Cards;

namespace Kartografowie.Shapes
{
    public static class OptionValidation
    {
        public static IEnumerable<string> Errors(IEnumerable<DiscoveryCard> cards)
        {
            var ids = new HashSet<string>();
            foreach (var card in cards)
            {
                var options = card.Options;
                if (card.IsRuins != (options == null || options.Length == 0))
                    yield return $"{card.CardId}: unexpected option count";
                if (options == null) continue;
                for (int i = 0; i < options.Length; i++)
                {
                    var option = options[i];
                    string label = $"{card.CardId}[{i}]";
                    if (string.IsNullOrWhiteSpace(option?.OptionId) || !ids.Add(option.OptionId))
                        yield return $"{label}: missing or duplicate option ID";
                    foreach (var error in ShapeValidation.Errors(new[] { option?.Definition }))
                        yield return $"{label}: {error}";
                }
            }
        }
    }
}
