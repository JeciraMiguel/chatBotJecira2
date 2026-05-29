namespace ChatBotJecira.Core.Utilities
{
    /// <summary>
    /// Centralises the input rules required by the Part 2 brief
    /// (empty input, 500 character limit, keyword matching).
    /// </summary>
    public static class InputValidator
    {
        public const int MaxLength = 500;

        public static bool IsEmpty(string? input) => string.IsNullOrWhiteSpace(input);

        public static bool IsTooLong(string? input) =>
            input != null && input.Trim().Length > MaxLength;

        /// <summary>
        /// Case-insensitive "contains" check that works even when the keyword
        /// appears in the middle of a sentence.
        /// </summary>
        public static bool ContainsKeyword(string input, string keyword)
        {
            if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(keyword))
                return false;

            return input.ToLowerInvariant().Contains(keyword.ToLowerInvariant());
        }
    }
}
