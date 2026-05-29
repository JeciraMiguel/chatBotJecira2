using ChatBotJecira.Utilities;

using System.Linq;

namespace ChatBotJecira.Utilities
{
    public static class InputValidator
    {
        public static bool IsNullOrEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        public static bool ContainsKeyword(string input, string[] keywords)
        {
            if (input == null || keywords == null) return false;
            string lowerInput = input.ToLowerInvariant();
            return keywords.Any(k => !string.IsNullOrWhiteSpace(k) && lowerInput.Contains(k.ToLowerInvariant()));
        }
    }
}