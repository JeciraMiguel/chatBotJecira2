using ChatBotJecira.Constants;
using ChatBotJecira.Models;
using ChatBotJecira.Services;
using ChatBotJecira.Utilities;


using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using ChatBotJecira.Models;
using ChatBotJecira.Utilities;
using ChatBotJecira.Constants;
using System.Threading.Tasks;

namespace ChatBotJecira.Services
{
    public class ChatbotService
    {
        private readonly List<dynamic> _responses;
        private User _currentUser;

        public ChatbotService()
        {
            _responses = LoadResponses();
        }

        public void Start()
        {
            UiService.ShowHeader();

            // Play greeting audio synchronously before asking name
            AudioService.PlayGreetingSound();

            InitializeUser();

            UiService.PrintDivider();
            UiService.PrintColoredMessage("Type 'help' to see sample topics, or 'exit' to quit.", ConsoleColor.DarkMagenta);

            RunLoop().GetAwaiter().GetResult();
        }

        private void InitializeUser()
        {
            Console.Write("Please enter your name: ");
            string name = Console.ReadLine()?.Trim();
            if (InputValidator.IsNullOrEmpty(name))
            {
                name = "Guest";
            }

            Console.Write("Are you a professor? (yes/no): ");
            string roleAnswer = Console.ReadLine()?.Trim().ToLowerInvariant();
            string role = (roleAnswer == "yes" || roleAnswer == "y") ? "professor" : "general";

            _currentUser = new User { Name = name, Role = role };

            // Personalized welcome
            string welcome = $"Welcome, {_currentUser.Name}!";
            if (_currentUser.IsProfessor)
            {
                welcome += BotResponses.ProfessorWelcomeSuffix;
            }
            UiService.PrintColoredMessage(welcome, ConsoleColor.Magenta);
        }

        private async Task RunLoop()
        {
            while (true)
            {
                Console.Write($"\n{_currentUser.Name}, ask me something: ");
                string input = Console.ReadLine();

                if (InputValidator.IsNullOrEmpty(input))
                {
                    UiService.PrintColoredMessage(BotResponses.InvalidInputResponse, ConsoleColor.Yellow);
                    continue;
                }

                string trimmedLower = input.Trim();

                if (trimmedLower.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    EndSession();
                    break;
                }

                if (trimmedLower.Equals("help", StringComparison.OrdinalIgnoreCase))
                {
                    ShowHelp();
                    continue;
                }

                await HandleQueryAsync(trimmedLower);
            }
        }

        private void ShowHelp()
        {
            UiService.PrintDivider();
            UiService.PrintColoredMessage("Sample topics:", ConsoleColor.DarkMagenta);
            UiService.PrintColoredMessage("- password safety  - phishing  - safe browsing", ConsoleColor.Magenta);
            if (_currentUser.IsProfessor)
            {
                UiService.PrintColoredMessage("- assessment rubrics  - grading guidance  - academic integrity", ConsoleColor.Magenta);
            }
            UiService.PrintDivider();
        }

        private async Task HandleQueryAsync(string query)
        {
            // simulate typing effect for responses
            foreach (var responseObj in _responses)
            {
                // keywords as string[]
                string[] keywords = responseObj.keywords.ToObject<string[]>();

                // optional roles array
                string[] roles = null;
                if (responseObj.roles != null)
                {
                    roles = responseObj.roles.ToObject<string[]>();
                }

                bool roleAllowed = true;
                if (roles != null && roles.Length > 0)
                {
                    // Only consider this response if current user's role is included
                    roleAllowed = Array.Exists(roles, r => string.Equals(r, _currentUser.Role, StringComparison.OrdinalIgnoreCase));
                }

                if (roleAllowed && InputValidator.ContainsKeyword(query, keywords))
                {
                    string reply = responseObj.reply.ToString();
                    await UiService.TypewriterEffect(reply, 20);
                    return;
                }
            }

            UiService.PrintColoredMessage(BotResponses.InvalidInputResponse, ConsoleColor.Red);
        }

        private void EndSession()
        {
            UiService.PrintDivider();
            UiService.PrintColoredMessage(BotResponses.FarewellMessage, ConsoleColor.DarkMagenta);
        }

        private List<dynamic> LoadResponses()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(baseDir, "Data", "responses.json");
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Could not find responses.json file.", filePath);
            }

            string jsonContent = File.ReadAllText(filePath);
            dynamic jsonObj = JsonConvert.DeserializeObject(jsonContent);
            return jsonObj.responses.ToObject<List<dynamic>>();
        }
    }
}