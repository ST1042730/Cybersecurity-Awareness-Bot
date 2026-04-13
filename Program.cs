using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cybersecurity_Awareness_Bot
{//start of namespace
    
     class Program
    {//start of class
        static void Main(string[] args)

        {//start of main
			Console.Title = "Cybersecurity Awareness Bot";
			// start of chat bot
			Console.WriteLine("Starting cybersecurity Bot...");
            Console.Clear();
            //shows the logo for the chat bot
            UIHelper.ShowLogo();
            //plays the greeting audio for the chatbot
            AudioPlayer.PlayGreeting();


            ChatBot bot = new ChatBot();
            bot.Start();

			while (true)
			{
				Console.ForegroundColor = ConsoleColor.Green;
				Console.Write("\nYou: ");
				Console.ResetColor();

				string input = Console.ReadLine();
				bot.Respond(input);
			}


		}//end of main
    }//end of class
}//end of namespace 
