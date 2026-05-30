using System;
using System.Collections.Generic;
using System.Media;
using System.IO;

namespace CyberSecurityChatbot_P2
{
    public class ChatBot
    {
        // Stores the user's name
        public string UserName { get; set; } = "";

        // Remembers the user's favourite topic
        public string UserInterest { get; set; } = "";

        // Tracks the last topic so the bot can answer follow-up questions
        public string LastTopic { get; set; } = "";
        // Used to pick random responses
        private Random random = new Random();

        // Dictionary with one response per keyword
        private Dictionary<string, string> keywordResponses = new Dictionary<string, string>()
        {
            { "about",        "I'm your friendly cybersecurity sidekick — here to keep you safe online!" },
            { "purpose",      "My job is to teach you how to avoid phishing, create strong passwords, and browse safely." },
            { "cybersecurity","Cybersecurity is like locking your digital doors and windows to keep hackers out!" },
            { "virus",        "A virus is like a digital flu — it spreads and can damage your computer!" },
            { "encryption",   "Encryption scrambles your data into secret code so only the right person can read it." },
            { "malware",      "Malware (viruses, ransomware, spyware) tries to harm your data or spy on you. Keep your antivirus up to date!" },
            { "firewall",     "A firewall acts like a security guard, blocking unwanted access to your network." },
            { "hacker",       "Hackers try to break into systems — stay protected with updates and strong passwords!" },
            { "2fa",          "Two-factor authentication (2FA) is like double-locking your door — even if they steal your password, they still need your phone." },
            { "update",       "Software updates fix security holes — turn on automatic updates to stay protected!" },
            { "wifi",         "Public WiFi is risky — avoid online banking or shopping on open, unsecured networks." },
            { "ransomware",   "Ransomware locks your files and demands money — always back up your data to an external drive or the cloud!" },
            { "scam",         "Scammers use fake calls, emails, and websites to trick you. When in doubt, don't click — verify directly with the source." },
            { "safe browsing","Always check for 'https://' before entering any personal info. If a deal looks too good to be true, it probably is!" }
        };

        // Dictionary with multiple responses per topic — bot picks one randomly
        private Dictionary<string, List<string>> randomResponses = new Dictionary<string, List<string>>()
        {
            {
                "phishing", new List<string>()
                {
                    "Be cautious of emails asking for personal information — scammers often disguise themselves as trusted organisations.",
                    "Check the sender's email address carefully. Phishing emails often use addresses like 'support@paypa1.com' (notice the '1').",
                    "Never click links in unexpected emails. Rather go directly to the website by typing the address yourself.",
                    "Legitimate banks will never ask for your password by email. If they do, it's a phishing attempt!",
                    "Look out for urgent language like 'Your account will be closed!' — scammers use fear to make you act without thinking."
                }
            },
            {
                "password", new List<string>()
                {
                    "Use strong passwords! Try a passphrase like 'Lion#Runs@Sunset2026!' — never use '123456' or 'password'.",
                    "Never reuse passwords across different websites. If one gets breached, all your accounts are at risk.",
                    "Consider using a password manager like Bitwarden or 1Password to generate and store strong passwords.",
                    "Change your passwords immediately if you suspect a breach, and enable 2FA wherever possible.",
                    "A strong password is at least 12 characters long and includes uppercase, lowercase, numbers, and symbols."
                }
            },
            {
                "privacy", new List<string>()
                {
                    "Review your social media privacy settings — limit who can see your posts and personal information.",
                    "Be careful what you share online. Even your birthday can be used to steal your identity.",
                    "Use a VPN on public WiFi to encrypt your internet traffic and keep your browsing private.",
                    "Check which apps have access to your camera, microphone, and location — remove any you don't trust.",
                    "Read privacy policies before signing up for new services so you know what data they collect."
                }
            }
        };

        // Plays the voice greeting WAV file
        public void PlayVoiceGreeting()
        {
            try
            {
                string wavPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Greeting.wav");
                SoundPlayer player = new SoundPlayer(wavPath);
                player.Play();
            }
            catch (Exception)
            {
                // WAV file not found — just continue without sound
            }
        }

        // Main method that reads user input and returns a response
        public string GetResponse(string input)
        {
            string lower = input.ToLower().Trim();

            // Empty input check
            if (lower == "")
            {
                return "You didn't type anything. Please ask a question or type 'exit'.";
            }

            // Exit
            if (lower == "exit" || lower == "quit" || lower == "bye")
            {
                return "Goodbye " + UserName + "! Stay cyber-safe, and remember: think before you click!";
            }

            // Help
            if (lower.Contains("help") || lower.Contains("what can i ask"))
            {
                return "You can ask me about: password, phishing, privacy, malware, virus, encryption, firewall, 2fa, wifi, ransomware, scam, safe browsing, update. You can also say 'exit' to leave.";
            }

            // How are you
            if (lower.Contains("how are you"))
            {
                return "I'm just a bunch of code, but I'm functioning perfectly! More importantly, how are YOU doing today?";
            }

            // Memory: user tells the bot their name mid-conversation
            if (lower.Contains("my name is"))
            {
                int index = lower.IndexOf("my name is") + "my name is".Length;
                string newName = input.Substring(index).Trim();
                if (newName != "")
                {
                    UserName = newName;
                    return "Nice to meet you, " + UserName + "! I'll remember your name.";
                }
            }

            // Memory: user tells the bot their interest
            if (lower.Contains("i'm interested in") || lower.Contains("i am interested in"))
            {
                int index = lower.Contains("i'm interested in")
                    ? lower.IndexOf("i'm interested in") + "i'm interested in".Length
                    : lower.IndexOf("i am interested in") + "i am interested in".Length;

                string topic = input.Substring(index).Trim();

                // Check if the user already shared an interest before
                if (UserInterest != "")
                {
                    string oldInterest = UserInterest;
                    UserInterest = topic;
                    return "Interesting! You previously told me you were interested in " + oldInterest +
                           ", and now you're exploring " + topic + " as well. " +
                           "I love that you're expanding your cybersecurity knowledge, " + UserName + "! " +
                           "I'll keep " + topic + " in mind as we chat.";
                }

                // First time the user shares an interest
                UserInterest = topic;
                return "Got it, " + UserName + "! I'll remember that you're interested in " + topic + ". " +
                       "That's a great area to focus on — it's one of the most important parts of staying safe online. " +
                       "I'll make sure to bring it up when it's relevant to our conversation!";
            }
            // Sentiment detection — bot responds with empathy and shares a tip automatically
            if (lower.Contains("worried") || lower.Contains("scared") || lower.Contains("anxious"))
            {
                LastTopic = "phishing";
                string tip = GetRandomTip("phishing");
                return "It's completely understandable to feel that way — cyber threats are real. Here's something to help: " + tip;
            }

            if (lower.Contains("frustrated") || lower.Contains("angry"))
            {
                LastTopic = "password";
                string tip = GetRandomTip("password");
                return "I hear you — cybersecurity can feel overwhelming. Let's slow down. Here's a useful tip: " + tip;
            }

            if (lower.Contains("confused"))
            {
                LastTopic = "safe browsing";
                return "No problem at all! Let me try to explain more clearly. Here's a good starting point: " +
                       keywordResponses["safe browsing"];
            }

            if (lower.Contains("sad"))
            {
                LastTopic = "privacy";
                string tip = GetRandomTip("privacy");
                return "I'm sorry you're feeling down, " + UserName + ". Remember, every step you take to learn about cybersecurity is a win! Here's something useful: " + tip;
            }

            if (lower.Contains("happy") || lower.Contains("excited"))
            {
                LastTopic = "2fa";
                return "Love the energy, " + UserName + "! Let's keep that positivity going. Here's a great tip to make your accounts even safer: " +
                       keywordResponses["2fa"];
            }

            if (lower.Contains("great"))
            {
                LastTopic = "password";
                string tip = GetRandomTip("password");
                return "Fantastic! You're in the perfect mindset to learn. Here's a great security tip: " + tip;
            }

            if (lower.Contains("curious"))
            {
                LastTopic = "encryption";
                return "Curiosity is the best tool in cybersecurity, " + UserName + "! Here's something interesting to get you started: " +
                       keywordResponses["encryption"];
            }

            // Follow-up: user asks for more info on the last topic
            if (lower.Contains("tell me more") || lower.Contains("more details") || lower == "more")
            {
                if (LastTopic != "")
                {
                    return "Sure! Here's more about " + LastTopic + ": " + GetFollowUpTip(LastTopic);
                }
                else
                {
                    return "What topic would you like to know more about? Try asking about password, phishing, or privacy.";
                }
            }

            // Random response topics (password, phishing, privacy)
            foreach (string topic in randomResponses.Keys)
            {
                if (lower.Contains(topic))
                {
                    LastTopic = topic;
                    string response = GetRandomTip(topic);
                    return AddPersonalisation(response);
                }
            }

            // Single keyword responses
            foreach (string keyword in keywordResponses.Keys)
            {
                if (lower.Contains(keyword))
                {
                    LastTopic = keyword;
                    string response = keywordResponses[keyword];
                    return AddPersonalisation(response);
                }
            }

            // Default response for unrecognised input
            return "I'm not sure I understand that, " + UserName + ". Could you try rephrasing? Type 'help' to see what I can help with.";
        }

        // Returns a random tip for topics that have multiple responses
        private string GetRandomTip(string topic)
        {
            List<string> tips = randomResponses[topic];
            int index = random.Next(tips.Count);
            return tips[index];
        }

        // Returns a follow-up tip for the last topic discussed
        private string GetFollowUpTip(string topic)
        {
            if (randomResponses.ContainsKey(topic))
            {
                return GetRandomTip(topic);
            }
            else if (keywordResponses.ContainsKey(topic))
            {
                return keywordResponses[topic];
            }
            else
            {
                return "I don't have more details on that right now. Try asking about password, phishing, or privacy!";
            }
        }

        // Adds the user's name and interest to a response to make it feel personal
        private string AddPersonalisation(string response)
        {
            string result = UserName + ", " + response;

            if (UserInterest != "")
            {
                // Randomly pick one of three ways to remind the user the bot remembers them
                int pick = random.Next(3);

                if (pick == 0)
                {
                    result = result + " By the way, since you mentioned you're interested in " +
                             UserInterest + ", this topic connects closely to that!";
                }
                else if (pick == 1)
                {
                    result = result + " Remember when you told me you're interested in " +
                             UserInterest + "? This is very relevant to that!";
                }
                else
                {
                    result = result + " As someone who is interested in " +
                             UserInterest + ", this is something you'll definitely want to know!";
                }
            }

            return result;
        }
    }
}