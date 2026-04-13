using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace Cybersecurity_Awareness_Bot
{
	public class ChatBot
	{
		public string UserName { get; set; }

		// Memory: stores topics user asked about
		private List<string> userTopics = new List<string>();

		Random rand = new Random();

		public void Start()
		{
			Console.Write("Enter your name: ");
			UserName = Console.ReadLine();

			Console.WriteLine($"\nWelcome, {UserName}! 🔐");
			ShowMenu();
		}

		public void ShowMenu()
		{
			Console.WriteLine("\n=== CYBERSECURITY MENU ===");
			Console.WriteLine("1. Password Safety");
			Console.WriteLine("2. Phishing");
			Console.WriteLine("3. Safe Browsing");
			Console.WriteLine("4. Malware");
			Console.WriteLine("5. WiFi Security");
			Console.WriteLine("6. Email Safety");
			Console.WriteLine("7. Exit");
		}

		public void Respond(string input)
		{
			input = input?.ToLower();

			if (string.IsNullOrWhiteSpace(input))
			{
				Console.WriteLine("Please type something.");
				return;
			}

			// MENU SELECTION
			if (input == "1")
			{
				PasswordResponse();
			}
			else if (input == "2")
			{
				PhishingResponse();
			}
			else if (input == "3")
			{
				BrowsingResponse();
			}
			else if (input == "4")
			{
				MalwareResponse();
			}
			else if (input == "5")
			{
				WifiResponse();
			}
			else if (input == "6")
			{
				EmailResponse();
			}
			else if (input == "7" || input.Contains("exit"))
			{
				Console.WriteLine("Goodbye! Stay safe 🔐");
				Environment.Exit(0);
			}

			// TEXT INPUT (SMART MATCHING)
			else if (input.Contains("password"))
			{
				PasswordResponse();
			}
			else if (input.Contains("phishing"))
			{
				PhishingResponse();
			}
			else if (input.Contains("wifi"))
			{
				WifiResponse();
			}
			else if (input.Contains("virus") || input.Contains("malware"))
			{
				MalwareResponse();
			}
			else if (input.Contains("email"))
			{
				EmailResponse();
			}

			else if (input.Contains("hi") || input.Contains("hello"))
			{
				Console.WriteLine($"Hello {UserName}! 👋");
			}

			else
			{
				Console.WriteLine("I didn't understand. Choose a menu option or ask about security.");
			}
		}

		// RESPONSES WITH RANDOMIZATION + MEMORY

		private void PasswordResponse()
		{
			SaveTopic("Password");

			string[] responses = {
				"Use strong passwords with 12+ characters.",
				"Avoid using names or birthdays in passwords.",
				"Use a password manager for safety."
			};

			Console.WriteLine(GetRandom(responses));
		}

		private void PhishingResponse()
		{
			SaveTopic("Phishing");

			string[] responses = {
				"Don't click suspicious links.",
				"Check sender email carefully.",
				"Phishing emails try to trick you."
			};

			Console.WriteLine(GetRandom(responses));
		}

		private void BrowsingResponse()
		{
			SaveTopic("Browsing");

			Console.WriteLine("Always use HTTPS websites and avoid unsafe downloads.");
		}

		private void MalwareResponse()
		{
			SaveTopic("Malware");

			Console.WriteLine("Install antivirus and avoid unknown files.");
		}

		private void WifiResponse()
		{
			SaveTopic("WiFi");

			Console.WriteLine("Avoid public WiFi for sensitive transactions.");
		}

		private void EmailResponse()
		{
			SaveTopic("Email");

			Console.WriteLine("Do not open unknown attachments.");
		}

		// HELPER METHODS

		private string GetRandom(string[] options)
		{
			return options[rand.Next(options.Length)];
		}

		private void SaveTopic(string topic)
		{
			if (!userTopics.Contains(topic))
			{
				userTopics.Add(topic);
			}
		}
	}
}

