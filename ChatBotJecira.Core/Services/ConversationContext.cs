using ChatBotJecira.Core.Utilities;

namespace ChatBotJecira.Core.Services
{
    /// <summary>
    /// Keeps track of what the conversation is currently about so the bot can
    /// handle follow-ups like "tell me more" without restarting.
    /// </summary>
    public class ConversationContext
    {
        private readonly string[] _followUpPhrases =
        {
            "tell me more", "more", "another tip", "another one", "explain more",
            "explain", "go on", "continue", "what else", "give me another"
        };

        /// <summary>The last cybersecurity topic the bot talked about.</summary>
        public string? LastTopic { get; set; }

        public bool IsFollowUp(string input)
        {
            foreach (var phrase in _followUpPhrases)
            {
                if (InputValidator.ContainsKeyword(input, phrase))
                    return true;
            }
            return false;
        }
    }
}
