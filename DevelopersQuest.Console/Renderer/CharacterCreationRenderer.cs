using DevelopersQuest.Console.Character;
using System;

namespace DevelopersQuest.Console.Renderer
{
    public class CharacterCreationRenderer
    {
        public void Render(CharacterCreator creator, int selectedIndex)
        {
            System.Console.Clear();

            System.Console.ForegroundColor = ConsoleColor.Yellow;
            System.Console.WriteLine("==========================================");
            System.Console.WriteLine("          CHARACTER CREATION"              );
            System.Console.WriteLine("==========================================");

            System.Console.ResetColor();

            System.Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.WriteLine("STEP 1: CHARACTER NAME");
            System.Console.ResetColor();

            System.Console.WriteLine($"Name: {creator.Player.Name}");
            System.Console.WriteLine();

            System.Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.WriteLine("STEP 2: DISTRIBUTE BASE STATS");
            System.Console.ResetColor();

            System.Console.WriteLine($"Available points: {creator.AvailablePoints} / {CharacterCreator.StartingBonusPoints}");

            System.Console.WriteLine();

            var attributes = Enum.GetValues<Character.Attribute>();
            for (int i = 0; i < attributes.Length; i++)
            {
                var attribute = attributes[i];

                var value = creator.Player.BaseAttributes.GetValue(attribute);

                if (i == selectedIndex)
                {
                    System.Console.ForegroundColor = ConsoleColor.Yellow;
                    System.Console.Write(" > ");
                }
                else
                {
                    System.Console.Write("   ");
                }

                System.Console.Write($"{attribute,-15}");

                System.Console.Write($" [{new string('*', (int)Math.Min(value, 100))}]");

                System.Console.Write($" {value}");

                System.Console.ResetColor();
                System.Console.WriteLine();
            }

            System.Console.WriteLine();

            System.Console.ForegroundColor = ConsoleColor.DarkGray;
            System.Console.WriteLine("------------------------------------------");
            System.Console.WriteLine(" CONTROLS");
            System.Console.WriteLine(" UP / DOWN    Select attribute");
            System.Console.WriteLine(" LEFT / RIGHT Decrease / Increase");
            System.Console.WriteLine(" ENTER        Confirm character");
            System.Console.WriteLine(" ESC          Cancel");
            System.Console.WriteLine("------------------------------------------");
            System.Console.ResetColor();

            if (creator.CanConfirm())
            {
                System.Console.ForegroundColor = ConsoleColor.Green;
                System.Console.WriteLine("All points allocated! Press ENTER to confirm.");
                System.Console.ResetColor();
            }
            else
            {
                System.Console.ForegroundColor = ConsoleColor.DarkYellow;
                System.Console.WriteLine("Allocate all points before confirming.");
                System.Console.ResetColor();
            }
        }
    }
}
