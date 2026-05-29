using ChatBotJecira.Services;

using System;
using System.Threading.Tasks;

namespace ChatBotJecira.Services
{
    public static class UiService
    {
        public static void ShowHeader()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(@"
╔════════════════════════════════════════════════════════════════════╗
║                                                                    ║
║   ██╗   ██╗ █████╗ ███╗   ██╗██████╗ ███████╗███████╗████████╗     ║
║   ██║   ██║██╔══██╗████╗  ██║██╔══██╗██╔════╝██╔════╝╚══██╔══╝     ║
║   ██║   ██║███████║██╔██╗ ██║██║  ██║█████╗  ███████╗   ██║        ║
║   ╚██╗ ██╔╝██╔══██║██║╚██╗██║██║  ██║██╔══╝  ╚════██║   ██║        ║
║    ╚████╔╝ ██║  ██║██║ ╚████║██████╔╝███████╗███████║   ██║        ║
║     ╚═══╝  ╚═╝  ╚═╝╚═╝  ╚═══╝╚═════╝ ╚══════╝╚══════╝   ╚═╝        ║
║                                                                    ║
╚════════════════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
        }    

        public static void PrintColoredMessage(string message, ConsoleColor color = ConsoleColor.Magenta)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static async Task TypewriterEffect(string text, int delayMs = 30)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                await Task.Delay(delayMs);
            }
            Console.WriteLine();
        }

        public static void PrintDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(new string('─', 70));
            Console.ResetColor();
        }
    }
}