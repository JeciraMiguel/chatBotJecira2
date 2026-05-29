using ChatBotJecira.Services;

using ChatBotJecira.Services;

namespace ChatBotJecira
{
    class Program
    {
        static void Main(string[] args)
        {
            var chatbot = new ChatbotService();
            chatbot.Start();
        }
    }
}