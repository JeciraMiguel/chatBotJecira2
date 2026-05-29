namespace ChatBotJecira.Core.Constants
{
    /// <summary>Fixed text and branding shared between the logic and the UI.</summary>
    public static class BotInfo
    {
        public const string Name = "ChatBotJecira";

        /// <summary>The warm, first-person name Jecira uses when she talks.</summary>
        public const string FriendlyName = "Jecira";

        public const string Theme = "Your friendly cybersecurity companion";

        public const string EmptyInputWarning =
            "Go on, type something for me first and I'll help 💗";

        public const string TooLongWarning =
            "Goodness, that's a long one! Could you trim it down a touch for me — under 500 characters, please?";

        public const string UnexpectedError =
            "Oh dear, something went a little wrong on my end. Let's gently give that another go.";

        /// <summary>ASCII logo carried over from the Part 1 console version.</summary>
        public const string AsciiLogo =
@" ██╗   ██╗ █████╗ ███╗   ██╗██████╗ ███████╗████████╗
 ██║   ██║██╔══██╗████╗  ██║██╔══██╗██╔════╝╚══██╔══╝
 ██║   ██║███████║██╔██╗ ██║██║  ██║█████╗     ██║
 ╚██╗ ██╔╝██╔══██║██║╚██╗██║██║  ██║██╔══╝     ██║
  ╚████╔╝ ██║  ██║██║ ╚████║██████╔╝███████╗   ██║
   ╚═══╝  ╚═╝  ╚═╝╚═╝  ╚═══╝╚═════╝ ╚══════╝   ╚═╝   ";
    }
}
