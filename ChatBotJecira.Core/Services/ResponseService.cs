using ChatBotJecira.Core.Utilities;

namespace ChatBotJecira.Core.Services
{
    /// <summary>
    /// Holds the cybersecurity knowledge of the bot.
    /// Each topic maps to a list of possible replies so the bot can answer
    /// with variety (random responses). Synonyms map back to a canonical topic.
    /// </summary>
    public class ResponseService
    {
        private readonly Random _random = new();

        // Requirement: Dictionary<string, List<string>> for keywords and their responses.
        private readonly Dictionary<string, List<string>> _responses = new()
        {
            ["password"] = new()
            {
                "Honestly, the kindest thing you can do for yourself is give every account its own password. I know it's a pain, but reusing the same one everywhere is exactly what catches people out.",
                "My little secret? Let a password manager do the remembering for you. Then you can have one wonderfully strong password per site and never have to keep them all in your head.",
                "Steer clear of birthdays and pet names — those are the first things anyone would guess. A few random words strung together is far tougher to crack, and surprisingly easy to remember."
            },
            ["scam"] = new()
            {
                "If something feels too good to be true, trust that little voice of yours — it usually is. Take a breath before you click or pay anything.",
                "Scammers are counting on you to panic. The moment a message is screaming 'act now!', that's exactly when I'd want you to slow right down and check.",
                "Please never hand over a code or password just because someone's rushing you. Anyone genuine won't mind you taking a moment to make sure."
            },
            ["privacy"] = new()
            {
                "Have a little wander through your social media settings now and then — you'd be amazed how much ends up public without you ever choosing it.",
                "Here's my rule of thumb: if you wouldn't say it out loud to a stranger, think twice before posting it. The internet doesn't really forget.",
                "Switch off location sharing for the apps that don't truly need it. There's no good reason a torch app should know where you're sitting, is there?"
            },
            ["phishing"] = new()
            {
                "Phishing emails love to rush you. Before you click a single thing, hover over the link and have a proper look at who it's really from.",
                "If an email's suddenly asking for your password or bank details, I'd treat it with real suspicion and check straight with the company yourself.",
                "Keep an eye out for 'Dear Customer' and odd little spelling slips — the real companies usually know your name and get the details right."
            },
            ["malware"] = new()
            {
                "Keep your antivirus switched on and be a bit fussy about what you download. If you're not sure where it came from, it's really not worth the risk.",
                "Please don't open attachments you weren't expecting, even from people you trust — their account might not be in their hands anymore.",
                "So much of the nasty stuff sneaks in through out-of-date software, so keeping things updated genuinely keeps you safer."
            },
            ["wifi"] = new()
            {
                "I'd gently steer you away from banking or shopping on public wifi. If you really must, pop a VPN on first to keep things private.",
                "At home, change that default router password the very day you set it up, and make sure you're on WPA2 or WPA3.",
                "Turn off auto-connect so your phone doesn't quietly hop onto any old network it happens to stumble across."
            },
            ["update"] = new()
            {
                "I know those update reminders are a nuisance, but turning on automatic updates means you're looked after without ever having to think about it.",
                "Updates aren't just shiny new features — they quietly patch up the little holes that attackers go hunting for.",
                "Next time you see 'restart to update', try not to put it off for weeks like we all do. More often than not it's closing a real gap."
            },
            ["browsing"] = new()
            {
                "Before you type anything personal into a website, just glance up for that little padlock and the 'https'. No padlock, no details — simple as that.",
                "Keep your browser up to date and be wary of pop-ups promising you've won something. Spoiler, my love: you haven't.",
                "A good ad-blocker does more than tidy up your screen — it quietly keeps a lot of dodgy adverts from ever reaching you."
            },
            ["2fa"] = new()
            {
                "Honestly, switching on two-factor authentication is one of the kindest things you can do for your accounts — it stops nearly every break-in cold.",
                "If you can, lean on an authenticator app rather than text-message codes — it's that little bit safer.",
                "With 2FA on, even if someone gets hold of your password they're still locked out without that second code. Real peace of mind."
            }
        };

        // Gentle, general safety tips — used when a feeling is detected but no topic matched.
        private readonly List<string> _generalTips = new()
        {
            "A lovely place to start is switching on two-factor authentication for the accounts that matter most — quick to do, and it makes a real difference.",
            "Honestly, just keeping your phone and laptop updated takes care of a huge chunk of the worry for you.",
            "And whenever you're unsure about something, it's perfectly fine to stop and ask. That instinct of yours is half the battle."
        };

        // Maps the words a user might type to the canonical topic above.
        private readonly Dictionary<string, string> _keywordToTopic = new()
        {
            ["password"] = "password",
            ["passwords"] = "password",
            ["passphrase"] = "password",
            ["scam"] = "scam",
            ["scams"] = "scam",
            ["fraud"] = "scam",
            ["privacy"] = "privacy",
            ["private"] = "privacy",
            ["personal data"] = "privacy",
            ["phishing"] = "phishing",
            ["phish"] = "phishing",
            ["suspicious email"] = "phishing",
            ["malware"] = "malware",
            ["virus"] = "malware",
            ["ransomware"] = "malware",
            ["trojan"] = "malware",
            ["wifi"] = "wifi",
            ["wi-fi"] = "wifi",
            ["network"] = "wifi",
            ["router"] = "wifi",
            ["update"] = "update",
            ["updates"] = "update",
            ["patch"] = "update",
            ["browsing"] = "browsing",
            ["browser"] = "browsing",
            ["website"] = "browsing",
            ["2fa"] = "2fa",
            ["two-factor"] = "2fa",
            ["two factor"] = "2fa",
            ["authentication"] = "2fa"
        };

        /// <summary>The canonical topics the bot can talk about (for the help/fallback text).</summary>
        public IEnumerable<string> Topics => _responses.Keys;

        /// <summary>
        /// Finds the first topic whose keyword appears anywhere in the input.
        /// Returns null when nothing matches.
        /// </summary>
        public string? MatchTopic(string input)
        {
            foreach (var pair in _keywordToTopic)
            {
                if (InputValidator.ContainsKeyword(input, pair.Key))
                    return pair.Value;
            }
            return null;
        }

        /// <summary>Picks a random reply for a known topic.</summary>
        public string GetRandomResponse(string topic)
        {
            if (!_responses.TryGetValue(topic, out var list) || list.Count == 0)
                return GetRandomGeneralTip();

            return list[_random.Next(list.Count)];
        }

        public string GetRandomGeneralTip() => _generalTips[_random.Next(_generalTips.Count)];

        public string FallbackMessage()
        {
            string topics = string.Join(", ", Topics);
            return $"Hmm, I'm not quite sure I followed that one. I'm at my best with things like {topics} — ask me about any of those and I'll happily talk you through it.";
        }
    }
}
