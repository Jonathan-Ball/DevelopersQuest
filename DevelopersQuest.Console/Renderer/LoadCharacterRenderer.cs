//using DevelopersQuest.Console.Character;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace DevelopersQuest.Console.Renderer
//{
//    public class LoadCharacterRenderer
//    {
//        public void Render(List<Player> loadedPlayers, int selectedIndex)
//        {
//            System.Console.Clear();

//            System.Console.ForegroundColor = ConsoleColor.Yellow;
//            System.Console.WriteLine("==========================================");
//            System.Console.WriteLine("          CHARACTERS");
//            System.Console.WriteLine("==========================================");
//            System.Console.WriteLine();

//            System.Console.ResetColor();

//            for (int i = 0; i < loadedPlayers.Count; i++)
//            {
//                var player = loadedPlayers[i];

//                if (i == selectedIndex)
//                {
//                    System.Console.ForegroundColor = ConsoleColor.Yellow;
//                    System.Console.Write(" > ");
//                //}
//                else
//                {
//                    System.Console.Write("   ");
//                }

//                System.Console.WriteLine($"{i + 1}. {player.Name}");

//                System.Console.ResetColor();
//            }

//            System.Console.WriteLine();
//            System.Console.ForegroundColor = ConsoleColor.Gray;
//            System.Console.WriteLine("==========================================");
//            System.Console.WriteLine("          CHARACTER STATS");
//            System.Console.WriteLine("==========================================");

//            var attributes = Enum.GetValues<Character.Attribute>();
//            for (int i = 0; i < attributes.Length; i++)
//            {
//                var attribute = attributes[i];

//                var value = loadedPlayers[selectedIndex].BaseAttributes.GetValue(attribute);

//                System.Console.Write($"{attribute,-15}");

//                System.Console.Write($" [{new string('*', (int)Math.Min(value, 100))}]");

//                System.Console.Write($" {value}");

//                System.Console.ResetColor();
//                System.Console.WriteLine();
//            }

//            System.Console.WriteLine();

//            System.Console.ForegroundColor = ConsoleColor.DarkGray;
//            System.Console.WriteLine("------------------------------------------");
//            System.Console.WriteLine(" CONTROLS");
//            System.Console.WriteLine(" UP / DOWN    Select character");
//            System.Console.WriteLine(" ENTER        Confirm character");
//            System.Console.WriteLine(" DELETE       Delete character");
//            System.Console.WriteLine(" ESC          Cancel");
//            System.Console.WriteLine("------------------------------------------");
//            System.Console.ResetColor();
//        }
//    }
//}
