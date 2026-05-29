using System.Text;
using ChatBotJecira.Core.Constants;
using ChatBotJecira.Core.Models;
using ChatBotJecira.Core.Utilities;

namespace ChatBotJecira.Core.Services
{
    /// <summary>
    /// The brain of the chatbot. The WPF layer only talks to this class:
    /// it pushes user input in and listens to the <see cref="BotMessageReady"/>
    /// delegate for replies, so the UI never needs to know how answers are built.
    /// </summary>
    public class ChatEngine
    {
        private readonly ResponseService _responses = new();
        private readonly SentimentService _sentiment = new();
        private readonly ConversationContext _context = new();
        private readonly MemoryService _memory;

        /// <summary>
        /// Delegate used for Core -> UI communication (Part 2 requirement).
        /// The UI subscribes to render whatever the bot decides to say.
        /// </summary>
        public event Action<ChatMessage>? BotMessageReady;

        public User CurrentUser { get; } = new();

        public ChatEngine()
        {
            _memory = new MemoryService(_responses);
        }

        /// <summary>Sends the very first greeting (called when the window opens).</summary>
        public void Greet()
        {
            Say($"Hi there, I'm {BotInfo.FriendlyName}! 💗 Think of me as a friend who just happens " +
                "to know her way around staying safe online. Tell me your name if you like, and ask me " +
                "anything at all — passwords, scams, dodgy wifi, you name it. I've got you. 💗");
        }

        /// <summary>
        /// Processes one line of user input and raises the bot reply.
        /// Input validation (empty / too long) is handled by the caller so the
        /// user's bubble is never shown for invalid input.
        /// </summary>
        public void ProcessInput(string rawInput)
        {
            string input = rawInput.Trim();
            string lower = input.ToLowerInvariant();

            // 1. Learn anything new the user shared (name, favourite topic).
            string? learned = _memory.CaptureFromInput(input, CurrentUser);

            var reply = new StringBuilder();
            if (learned != null)
                reply.AppendLine(learned);

            // 2. Empathy first if a feeling is detected.
            string? empathy = _sentiment.DetectEmpathy(lower);
            if (empathy != null)
                reply.AppendLine(empathy);

            // 3. Follow-up ("tell me more") continues the previous topic.
            if (_context.IsFollowUp(lower) && _context.LastTopic != null)
            {
                reply.Append(_responses.GetRandomResponse(_context.LastTopic));
                Say(reply.ToString().Trim());
                return;
            }

            // 4. A real cybersecurity keyword was found.
            string? topic = _responses.MatchTopic(lower);
            if (topic != null)
            {
                _context.LastTopic = topic;

                string? personal = _memory.PersonalisedPrefix(CurrentUser, topic);
                if (personal != null)
                    reply.AppendLine(personal);

                reply.Append(_responses.GetRandomResponse(topic));
                Say(reply.ToString().Trim());
                return;
            }

            // 5. A feeling but no topic -> empathy + an automatic general tip.
            if (empathy != null)
            {
                _context.LastTopic = null;
                reply.Append(_responses.GetRandomGeneralTip());
                Say(reply.ToString().Trim());
                return;
            }

            // 6. We learned the user's name but there's nothing else to answer.
            if (learned != null && reply.Length > 0)
            {
                Say(reply.ToString().Trim());
                return;
            }

            // 7. Nothing matched -> friendly fallback that lists the topics.
            Say(_responses.FallbackMessage());
        }

        /// <summary>Raises a bot message through the delegate.</summary>
        private void Say(string text)
        {
            BotMessageReady?.Invoke(new ChatMessage(Sender.Bot, text));
        }
    }
}
