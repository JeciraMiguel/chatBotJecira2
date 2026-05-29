namespace ChatBotJecira.Core.Models
{
    public enum Sender
    {
        Bot,
        User
    }

    /// <summary>A single message shown in the chat window.</summary>
    public class ChatMessage
    {
        public Sender Sender { get; set; }
        public string Text { get; set; } = string.Empty;

        public ChatMessage() { }

        public ChatMessage(Sender sender, string text)
        {
            Sender = sender;
            Text = text;
        }
    }
}
