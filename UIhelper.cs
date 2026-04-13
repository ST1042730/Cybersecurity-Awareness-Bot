using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cybersecurity_Awareness_Bot
{
	public class UIHelper
	{
		// This method displays a styled ASCII logo and welcome screen in the console
		public static void ShowLogo()

		{
			// Change the text color to Cyan for better visual appearance
			Console.ForegroundColor = ConsoleColor.Cyan;
			// Print the ASCII art logo and system-style welcome message
			Console.WriteLine(@"

---------------------------------------------------------------------------------------------------------
         .......    .......    ......     ......    ...         ..    . ....    ....       ....         /
     ........   ........   ........   ........   ...        ...   ........   .....     ......          /
      ..   ..   ...  ...   ...        ...       ....   ...  ...   ...  ...   ...  ..   ...   ..       / 
      ..   ..   ...  ...   ...        ...       ....   ...  ...   ...  ...   ..   ...  ...   ..      / 
      .......   ........   ........   ........   ...   ...  ...   ..   ...   ..   ...  ...   ..     / 
     ........   ........    .......   ........   ...   ...  ...   ..   ...   ...  ..    ..   ..    / 
      ..        ...   ..        ...        ...   ...   ...  ...   ...  ...  ......      ..   ..   / 
      ..        ...   ..    .......   ........      ....  ....    ........   ...  ..   .....     /   
      ..        ...   ..   ........   ........      ...   ..      ........   ..   ...   .....   /
                                                                                               /
-----------------------------------------------------------------------------------------------

             💻  CYBERSECURITY BOT TERMINAL  💻

        [ User detected... Establishing secure link... ]
        [ Encryption active ████████████████ 100% ]

    ");

			// Reset the console color back to default so other text is normal
			Console.ResetColor();
		}

	}
}