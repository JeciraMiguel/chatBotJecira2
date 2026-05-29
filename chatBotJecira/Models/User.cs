namespace ChatBotJecira.Models
{
    public class User
    {
        public string Name { get; set; } = "Guest";
        public string Role { get; set; } = "general"; // "general" or "professor"
        public bool IsProfessor => Role?.ToLowerInvariant() == "professor";
    }
}