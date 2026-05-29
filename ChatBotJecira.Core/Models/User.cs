namespace ChatBotJecira.Core.Models
{
    /// <summary>
    /// Represents the person chatting with the bot. Carried over from Part 1
    /// and reused by the WPF interface in Part 2.
    /// </summary>
    public class User
    {
        public string Name { get; set; } = "Guest";

        /// <summary>The cybersecurity topic the user said they care about most.</summary>
        public string? FavoriteTopic { get; set; }
    }
}
