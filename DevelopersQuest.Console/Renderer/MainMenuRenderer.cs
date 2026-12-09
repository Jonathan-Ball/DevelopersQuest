using DevelopersQuest.Console.Enums;
using DevelopersQuest.Console.Menus;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.Renderer
{
    public class MainMenuRenderer
    {
        public void Render(MainMenuItem selectedItem)
        {
            System.Console.Clear();

            System.Console.WriteLine("==========================================");
            System.Console.WriteLine("       WELCOME TO DEVELOPERS QUEST"        );
            System.Console.WriteLine("==========================================");
            System.Console.WriteLine();

            foreach (MainMenuItem menuItem in Enum.GetValues<MainMenuItem>())
            {
                if (menuItem == selectedItem)
                {
                    System.Console.ForegroundColor = ConsoleColor.Yellow;
                    System.Console.Write(" > ");
                }
                else
                {
                    System.Console.Write("   ");
                }

                System.Console.WriteLine(menuItem.GetDescription());
                System.Console.ResetColor();
            }
        }
    }
}
