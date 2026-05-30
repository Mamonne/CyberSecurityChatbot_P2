using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CyberSecurityChatbot_P2
{
    public partial class MainWindow : Window
    {
        // The chatbot object that handles all responses
        private ChatBot bot = new ChatBot();

        // Tracks whether the user has entered their name yet
        private bool nameEntered = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Runs when the window first loads
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            bot.PlayVoiceGreeting();
            ShowBotMessage("Welcome to CyberBot! Before we begin, what is your name?");
            TxtStatus.Text = "Enter your name to get started.";
        }

        // Send button click
        private void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        // Allow the user to press Enter to send
        private void TxtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        // Handles sending a message and displaying the response
        private void SendMessage()
        {
            string userText = TxtInput.Text.Trim();

            if (userText == "")
            {
                ShowErrorMessage("You didn't type anything. Please enter a message.");
                return;
            }

            TxtInput.Clear();

            // First message is always the user's name
            if (!nameEntered)
            {
                // Check the name only has letters and spaces
                bool nameIsValid = true;
                foreach (char c in userText)
                {
                    if (!char.IsLetter(c) && c != ' ')
                    {
                        nameIsValid = false;
                        break;
                    }
                }

                if (!nameIsValid)
                {
                    ShowErrorMessage("Names can only contain letters and spaces. Please try again.");
                    return;
                }

                // Save the name and welcome the user
                bot.UserName = userText;
                nameEntered = true;

                ShowUserMessage(userText);
                TxtUserLabel.Text = "User: " + bot.UserName;
                TxtStatus.Text = "Logged in as " + bot.UserName + ". Type a topic or click a button above.";
                ShowBotMessage("Hello " + bot.UserName + "! Ready to stay cyber-safe? Ask me about passwords, phishing, malware, wifi, 2fa, encryption, ransomware, or type 'help' for the full list.");
                return;
            }

            // Normal chat — show the user message then get a bot response
            ShowUserMessage(userText);

            string response = bot.GetResponse(userText);
            ShowBotMessage(response);

            TxtStatus.Text = "Type a message or click a topic button above.";

            // Close the window if the user wants to exit
            string lower = userText.ToLower().Trim();
            if (lower == "exit" || lower == "quit" || lower == "bye")
            {
                var timer = new System.Windows.Threading.DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(2);
                timer.Tick += (s, args) =>
                {
                    timer.Stop();
                    Close();
                };
                timer.Start();
            }
        }

        // Topic button clicks — fills in the input box and sends
        private void TopicButton_Click(object sender, RoutedEventArgs e)
        {
            if (!nameEntered)
            {
                ShowErrorMessage("Please enter your name first.");
                return;
            }

            Button clicked = (Button)sender;
            TxtInput.Text = clicked.Content.ToString();
            SendMessage();
        }

        // Clear the chat panel
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ChatPanel.Children.Clear();
            ShowBotMessage("Chat cleared! What would you like to know about cybersecurity?");
        }

        // Adds a bot message bubble (left side, dark blue background)
        private void ShowBotMessage(string message)
        {
            // Sender label
            TextBlock sender = new TextBlock();
            sender.Text = "CyberBot:";
            sender.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 156));
            sender.FontSize = 11;
            sender.FontWeight = FontWeights.Bold;
            sender.FontFamily = new FontFamily("Consolas");
            sender.Margin = new Thickness(0, 0, 0, 2);

            // Message text
            TextBlock text = new TextBlock();
            text.Text = message;
            text.Foreground = new SolidColorBrush(Color.FromRgb(230, 237, 243));
            text.FontSize = 13;
            text.TextWrapping = TextWrapping.Wrap;

            // Stack sender label and message together
            StackPanel stack = new StackPanel();
            stack.Children.Add(sender);
            stack.Children.Add(text);

            // Bubble border
            Border bubble = new Border();
            bubble.Background = new SolidColorBrush(Color.FromRgb(28, 35, 51));
            bubble.Padding = new Thickness(12, 8, 12, 8);
            bubble.Margin = new Thickness(0, 4, 80, 4);
            bubble.HorizontalAlignment = HorizontalAlignment.Left;
            bubble.Child = stack;

            ChatPanel.Children.Add(bubble);
            ChatScroller.ScrollToBottom();
        }

        // Adds a user message bubble (right side, green background)
        private void ShowUserMessage(string message)
        {
            // Sender label
            TextBlock sender = new TextBlock();
            sender.Text = "You:";
            sender.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 156));
            sender.FontSize = 11;
            sender.FontWeight = FontWeights.Bold;
            sender.FontFamily = new FontFamily("Consolas");
            sender.Margin = new Thickness(0, 0, 0, 2);
            sender.HorizontalAlignment = HorizontalAlignment.Right;

            // Message text
            TextBlock text = new TextBlock();
            text.Text = message;
            text.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 156));
            text.FontSize = 13;
            text.TextWrapping = TextWrapping.Wrap;
            text.HorizontalAlignment = HorizontalAlignment.Right;

            // Stack sender label and message together
            StackPanel stack = new StackPanel();
            stack.Children.Add(sender);
            stack.Children.Add(text);

            // Bubble border
            Border bubble = new Border();
            bubble.Background = new SolidColorBrush(Color.FromRgb(0, 68, 42));
            bubble.Padding = new Thickness(12, 8, 12, 8);
            bubble.Margin = new Thickness(80, 4, 0, 4);
            bubble.HorizontalAlignment = HorizontalAlignment.Right;
            bubble.Child = stack;

            ChatPanel.Children.Add(bubble);
            ChatScroller.ScrollToBottom();
        }

        // Adds a red error message bubble
        private void ShowErrorMessage(string message)
        {
            // Sender label
            TextBlock sender = new TextBlock();
            sender.Text = "System:";
            sender.Foreground = new SolidColorBrush(Color.FromRgb(255, 123, 114));
            sender.FontSize = 11;
            sender.FontWeight = FontWeights.Bold;
            sender.FontFamily = new FontFamily("Consolas");
            sender.Margin = new Thickness(0, 0, 0, 2);

            // Message text
            TextBlock text = new TextBlock();
            text.Text = "Warning: " + message;
            text.Foreground = new SolidColorBrush(Color.FromRgb(255, 123, 114));
            text.FontSize = 13;
            text.TextWrapping = TextWrapping.Wrap;

            // Stack sender label and message together
            StackPanel stack = new StackPanel();
            stack.Children.Add(sender);
            stack.Children.Add(text);

            // Bubble border
            Border bubble = new Border();
            bubble.Background = new SolidColorBrush(Color.FromRgb(61, 16, 16));
            bubble.Padding = new Thickness(12, 8, 12, 8);
            bubble.Margin = new Thickness(0, 4, 80, 4);
            bubble.HorizontalAlignment = HorizontalAlignment.Left;
            bubble.Child = stack;

            ChatPanel.Children.Add(bubble);
            ChatScroller.ScrollToBottom();
        }
    }
}