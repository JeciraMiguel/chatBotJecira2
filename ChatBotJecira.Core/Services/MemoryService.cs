using ChatBotJecira.Core.Models;

namespace ChatBotJecira.Core.Services
{
    /// <summary>
    /// Remembers things the user shares (name, favourite topic) so the bot can
    /// personalise later replies. Backed by a Dictionary as required by the brief.
    /// </summary>
    public class MemoryService
    {
        private readonly Dictionary<string, string> _memory = new();
        private readonly ResponseService _responses;

        public MemoryService(ResponseService responses)
        {
            _responses = responses;
        }

        /// <summary>
        /// Scans the input for things worth remembering, updating the user model.
        /// Returns an optional confirmation line, or null if nothing was learned.
        /// </summary>
        public string? CaptureFromInput(string input, User user)
        {
            string lower = input.ToLowerInvariant();
            string? note = null;

            // --- Name: "my name is X", "i'm X", "call me X" ---
            string? name = ExtractAfter(lower, "my name is")
                        ?? ExtractAfter(lower, "call me")
                        ?? ExtractAfter(lower, "i am ")
                        ?? ExtractAfter(lower, "i'm ");
            if (!string.IsNullOrWhiteSpace(name))
            {
                string clean = Capitalise(FirstWord(name));
                if (clean.Length > 1)
                {
                    user.Name = clean;
                    _memory["name"] = clean;
                    note = $"It's lovely to meet you, {clean}! 💗 I'll keep that in mind for the rest of our chat.";
                }
            }

            // --- Favourite topic: "interested in X", "i like X", "care about X" ---
            string? topic = _responses.MatchTopic(lower);
            if (topic != null &&
                (lower.Contains("interested in") || lower.Contains("i like") ||
                 lower.Contains("care about") || lower.Contains("worried about")))
            {
                user.FavoriteTopic = topic;
                _memory["favorite"] = topic;
            }

            return note;
        }

        /// <summary>
        /// Builds a personalised lead-in when we know the user cares about this topic.
        /// </summary>
        public string? PersonalisedPrefix(User user, string topic)
        {
            if (!string.IsNullOrEmpty(user.FavoriteTopic) &&
                string.Equals(user.FavoriteTopic, topic, StringComparison.OrdinalIgnoreCase))
            {
                return $"Since I know {topic} is close to your heart, I think you'll like this —";
            }
            return null;
        }

        public bool Knows(string key) => _memory.ContainsKey(key);

        public string? Get(string key) => _memory.TryGetValue(key, out var v) ? v : null;

        // --- helpers ---
        private static string? ExtractAfter(string text, string marker)
        {
            int idx = text.IndexOf(marker, StringComparison.Ordinal);
            if (idx < 0) return null;
            return text[(idx + marker.Length)..].Trim();
        }

        private static string FirstWord(string text)
        {
            text = text.Trim();
            int space = text.IndexOf(' ');
            return space < 0 ? text : text[..space];
        }

        private static string Capitalise(string word)
        {
            word = word.Trim();
            if (word.Length == 0) return word;
            return char.ToUpperInvariant(word[0]) + word[1..];
        }
    }
}
