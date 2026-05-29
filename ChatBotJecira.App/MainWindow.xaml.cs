using ChatBotJecira.Core.Constants;
using ChatBotJecira.Core.Models;
using ChatBotJecira.Core.Services;
using ChatBotJecira.Core.Utilities;
using System.Collections.ObjectModel;
using System.IO;
using System.Media;
using System.Printing;
using System.Windows;
using System.Windows.Input;

namespace ChatBotJecira.App
{
    public partial class MainWindow : Window
    {
        private readonly ChatEngine _engine = new();
        private readonly ObservableCollection<ChatMessage> _messages = new();

        public MainWindow()
        {
            InitializeComponent();

            // Bind the chat list and wire the Core -> UI delegate.
            MessagesList.ItemsSource = _messages;
            _engine.BotMessageReady += OnBotMessage;

            LogoText.Text = BotInfo.AsciiLogo;

            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            PlayGreetingSound();   // voice plays on startup (carried over from Part 1)
            _engine.Greet();
            InputBox.Focus();
        }

        /// <summary>Called by the engine through its delegate whenever the bot speaks.</summary>
        private void OnBotMessage(ChatMessage message)
        {
            _messages.Add(message);
            ScrollToBottom();
        }

        private void SendButton_Click(object sender, RoutedEventArgs e) => Send();

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Send();
                e.Handled = true;
            }
        }

        private void Send()
        {
            string text = InputBox.Text;

            // --- Edge cases required by the brief ---
            if (InputValidator.IsEmpty(text))
            {
                ShowStatus(BotInfo.EmptyInputWarning);
                return;
            }

            if (InputValidator.IsTooLong(text))
            {
                ShowStatus(BotInfo.TooLongWarning);
                return;
            }

            ClearStatus();

            // Show the user's message, then let the engine reply.
            _messages.Add(new ChatMessage(Sender.User, text.Trim()));
            ScrollToBottom();
            InputBox.Clear();

            try
            {
                _engine.ProcessInput(text);
            }
            catch (Exception)
            {
                // Any unexpected error is caught so the app never crashes.
                _messages.Add(new ChatMessage(Sender.Bot, BotInfo.UnexpectedError));
                ScrollToBottom();
            }
        }

        private void PlayGreetingSound()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                           "Assets", "Voicegreeting.wav");
                if (File.Exists(path))
                {
                    var player = new SoundPlayer(path);
                    player.Play();   // async; never blocks the UI
                }
            }
            catch (Exception)
            {
                // Audio is non-critical; ignore failures silently.
            }
        }

        private void ShowStatus(string message) => StatusText.Text = message;

        private void ClearStatus() => StatusText.Text = string.Empty;

        private void ScrollToBottom() => ChatScroll.ScrollToEnd();
    }
}
