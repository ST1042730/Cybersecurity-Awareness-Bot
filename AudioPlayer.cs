using System;
using System.Media;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cybersecurity_Awareness_Bot
{
    public class AudioPlayer
    {

		// This method plays a greeting audio file
		public static void PlayGreeting()
        {
            try
            {
				// Create a SoundPlayer object and give the file path of the .wav file
				SoundPlayer player = new SoundPlayer(@"C:\Users\Miguel Chemaly\Downloads\greeting.wav");
				// Load the audio file into memory
				player.Load();
				// Play the audio file and wait until it finishes
				player.PlaySync();
            }
            catch (Exception )
            {
            
            }
			// This message will display if the file is missing or cannot be played
			Console.WriteLine("Audio file not found or cannot be played.");
        }
    }
}
