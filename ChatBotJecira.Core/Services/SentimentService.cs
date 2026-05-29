using ChatBotJecira.Core.Utilities;

namespace ChatBotJecira.Core.Services
{
    /// <summary>
    /// Detects the user's emotional state from their words and returns an
    /// empathetic line. The ChatEngine then follows it with a real tip.
    /// </summary>
    public class SentimentService
    {
        private readonly Dictionary<string, string> _empathyBySentiment = new()
        {
            ["worried"] = "Aw, I can hear you're worried — but you've come to the right place, and we'll sort this out together, I promise. 💗",
            ["scared"] = "Hey, it's completely okay to feel scared about this. Take a breath for me — I'll walk you through it nice and gently.",
            ["frustrated"] = "I completely get the frustration, lovely — this stuff can be such a headache. Let me make it simpler for you.",
            ["annoyed"] = "I'm sorry this is getting on your nerves. Let me give you something that actually helps, then.",
            ["curious"] = "Ooh, I do love that you're curious! Here's a little something I think you'll enjoy.",
            ["confused"] = "No need to fret — it's a confusing one for nearly everybody. Let me clear it up for you.",
            ["happy"] = "Aw, it's lovely to catch you in such good spirits! 💗 Here's a little something to keep the day going."
        };

        /// <summary>
        /// Returns an empathetic message if a feeling word is detected, otherwise null.
        /// </summary>
        public string? DetectEmpathy(string input)
        {
            foreach (var pair in _empathyBySentiment)
            {
                if (InputValidator.ContainsKeyword(input, pair.Key))
                    return pair.Value;
            }
            return null;
        }
    }
}
