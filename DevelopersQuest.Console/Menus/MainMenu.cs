using DevelopersQuest.Console.Character;
using DevelopersQuest.Console.Renderer;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace DevelopersQuest.Console.Menus
{
    public class MainMenu
    {
        private readonly MainMenuRenderer _renderer;

        public MainMenu()
        {
            _renderer = new MainMenuRenderer();
        }

        public MainMenuItem Run()
        {
            System.Console.Clear();

            MainMenuItem selection = MainMenuItem.PlayGame;

            while (true)
            {
                _renderer.Render(selection);

                var key = System.Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selection--;
                        if (selection < 0) selection = (MainMenuItem)(Enum.GetValues<MainMenuItem>().Length - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        selection++;
                        if (selection >= (MainMenuItem)Enum.GetValues<MainMenuItem>().Length) selection = 0;
                        break;
                    case ConsoleKey.Enter:
                        return selection;
                    case ConsoleKey.Escape:
                        break;
                }
            }
        }
    }
}
