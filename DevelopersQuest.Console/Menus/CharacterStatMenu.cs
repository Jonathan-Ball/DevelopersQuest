using DevelopersQuest.Console.Character;
using DevelopersQuest.Console.Renderer;
using DevelopersQuest.Console.Stats;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.Menus
{
    public class CharacterStatMenu
    {
        private readonly CharacterStatsRenderer _renderer = new CharacterStatsRenderer();

        public void Run(Player player, CombatStats stats)
        {
            if (player == null)
            {
                System.Console.WriteLine("No player character loaded.");
                return;
            }

            var selectedIndex = 0;
            while (true)
            {
                _renderer.Render(player, stats, selectedIndex);

                var key = System.Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex--;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex++;
                        break;
                    case ConsoleKey.RightArrow:
                        break;
                    case ConsoleKey.LeftArrow:
                        break;
                    case ConsoleKey.Enter:
                        break;
                    case ConsoleKey.Escape:
                        return;
                }
            }
        }
    }
}
